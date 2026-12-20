using Lertaro.Core.Wire;
using Lertaro.PluginSdk.Helpers;
using Lertaro.Core.IndexV2;

using Lertaro.Core.IndexV2.Search;
using Lertaro.Core.SearchIndex;

namespace Lertaro.Core.Indexer.Usn;

// Fans a query out across every local drive's LiveIndex. Unlike the old RuntimeIndex-based coordinator
// (which held UsnIndexer's single coarse lock for the ENTIRE search, serializing all drives' searches
// against each other AND against USN update application), each LiveIndex now owns its own
// reader-writer lock -- so the outer lock here only protects the brief `.ToArray()` snapshot of which
// drives currently exist, not the search work itself. Strictly finer-grained than before, never coarser.
internal static class SearchCoordinator
{
    public static void SearchStreaming(
        Dictionary<string, LiveIndex> recordIndexes,
        object lockObj,
        string query,
        int limit,
        Action<SearchResult> onResult,
        CancellationToken token,
        string? directoryFilter,
        string? fileNameFilter = null,
        SearchCategoryFilter category = SearchCategoryFilter.All,
        bool progressive = false,
        Action<SearchResult>? onPreview = null)
    {
        var __t = Lertaro.Core.SearchIndex.PerfTrace.Begin();
        KeyValuePair<string, LiveIndex>[] drives;
        lock (lockObj)
        {
            drives = recordIndexes.ToArray();
        }

        Lertaro.Core.SearchIndex.PerfTrace.Mark("coord.lock", __t, drives.Length);
        if (drives.Length == 0 || limit <= 0)
            return;

        if (drives.Length == 1)
        {
            SearchDrive(drives[0].Value, onResult, progressive, onPreview);
            return;
        }

        if (progressive && limit < int.MaxValue)
        {
            // The quick/inline surface wants rows while the query is still running. Each drive keeps its
            // own bounded top-N and the App performs the final cross-drive ranking, so emitting before the
            // slowest drive finishes can only change display order, never hide a candidate.
            Parallel.For(0, drives.Length, ParallelOptionsFor(drives.Length, token), i =>
            {
                try
                {
                    SearchDrive(drives[i].Value, onResult, progressive, onPreview);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    Logger.Log($"[SearchCoordinator] Progressive search of drive {drives[i].Key} failed; its rows are left out: {ex.Message}", LogLevel.Error);
                }
            });
            return;
        }

        // A bounded limit cuts rows, so the cut has to be by rank across ALL drives: sharing the budget
        // first-come let whichever drive answered first fill it, and the best row on a slower drive never
        // arrived. Each drive returns its own best `limit`, and the global best `limit` is among their union.
        //
        // ponytail: buffers up to drives * limit rows and gives up streaming for bounded queries (the quick
        // and inline windows, a few hundred rows). The latency price is on a multi-drive machine: the first
        // row reaches the window only after the slowest drive's search returns, where the streaming path
        // below shows each drive's rows as they arrive. The unbounded full window keeps that streaming path,
        // where nothing is cut and arrival order does not matter.
        //
        // One drive's search failing (a plugin alias provider throwing, an index whose compaction just
        // failed) must not cost the other drives their rows -- here the whole fan-out's rows are still
        // buffered when the exception surfaces, where the streaming path below has already handed its own
        // rows over. Cancelling stays fatal: that is how the caller stops a search, not a drive failing.
        if (limit < int.MaxValue)
        {
            var buffered = new List<SearchResult>[drives.Length];
            var __fan = Lertaro.Core.SearchIndex.PerfTrace.Begin();
            Parallel.For(0, drives.Length, ParallelOptionsFor(drives.Length, token), i =>
            {
                var rows = buffered[i] = new List<SearchResult>();
                try
                {
                    // SearchDrive skips an unusable index quietly, as the other paths do; anything else it
                    // throws is logged below.
                    SearchDrive(drives[i].Value, rows.Add);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    Logger.Log($"[SearchCoordinator] Search of drive {drives[i].Key} failed; its rows are left out: {ex.Message}", LogLevel.Error);
                }
            });
            Lertaro.Core.SearchIndex.PerfTrace.Mark("coord.fanout", __fan, drives.Length);
            var __sort = Lertaro.Core.SearchIndex.PerfTrace.Begin();
            var __ordered = buffered.SelectMany(rows => rows).OrderBy(row => row, SearchCandidateComparer.Instance).Take(limit).ToList();
            Lertaro.Core.SearchIndex.PerfTrace.Mark("coord.sort", __sort, __ordered.Count);
            var __emit = Lertaro.Core.SearchIndex.PerfTrace.Begin();
            foreach (var row in __ordered)
            {
                token.ThrowIfCancellationRequested();
                onResult(row);
            }
            Lertaro.Core.SearchIndex.PerfTrace.Mark("coord.emit", __emit, __ordered.Count);
            return;
        }

        Parallel.For(0, drives.Length, ParallelOptionsFor(drives.Length, token), i =>
            // Emits with no lock held. Wrapping onResult in a lock serialised every drive's emission behind
            // whichever pipe write is currently parked on the pump's backpressure, so one slow client
            // stalled every other drive as well. The wire itself stays serialised -- the pump has one
            // consumer task writing the response -- but the callback is reachable concurrently, which is
            // why SearchStreamPump.CreateResultChannel sets SingleWriter = false. Cross-drive arrival order
            // is not meaningful: consumers merge by the shared RankSortKey.
            SearchDrive(drives[i].Value, onResult));

        // An index a failed save left unusable (LiveIndex.Compact) can stay registered until its drive's
        // recovery replaces it, and one a rebuild just swapped out is disposed. A read of either throws
        // ObjectDisposedException as it starts; skip that drive, as NetworkIndex.SearchStreaming does. A
        // swapped-out index may not get as far as a read: Dispose bumps no revision and leaves SearchPages,
        // so a page cached just before the swap can still replay. An unusable one cannot, since Compact's
        // failure path bumps the revision.
        void SearchDrive(LiveIndex live, Action<SearchResult> emit, bool useProgressive = false,
            Action<SearchResult>? preview = null)
        {
            try
            {
                IndexV2Searcher.SearchStreaming(live, query, limit, emit, token, directoryFilter, fileNameFilter,
                    category, useProgressive, preview);
            }
            catch (ObjectDisposedException)
            {
            }
        }
    }

    private static ParallelOptions ParallelOptionsFor(int driveCount, CancellationToken token) => new()
    {
        CancellationToken = token,
        MaxDegreeOfParallelism = Math.Min(driveCount, Math.Clamp(Environment.ProcessorCount, 2, 8))
    };

    // No fan-out here, unlike the search above: a path lives on exactly one drive, and every other
    // drive's index rejects it on the source-root prefix check before doing any work.
    public static bool EnumerateDirectory(
        Dictionary<string, LiveIndex> recordIndexes,
        object lockObj,
        string path,
        bool recursive,
        string[]? patterns,
        int limit,
        Action<SearchResult> onResult,
        CancellationToken token)
    {
        LiveIndex[] drives;
        lock (lockObj)
        {
            drives = recordIndexes.Values.ToArray();
        }

        foreach (var drive in drives)
        {
            token.ThrowIfCancellationRequested();
            try
            {
                if (IndexV2Searcher.EnumerateDirectory(drive, path, recursive, patterns, limit, onResult, token))
                    return true;
            }
            catch (ObjectDisposedException)
            {
                // Unusable or swapped out, as in SearchStreaming: skipped, so paths on the drives listed after
                // it still list. A path on that drive ends "not indexed", which the index-only listing clients
                // show as empty; a swapped-out index's replacement is not consulted.
            }
        }
        return false;
    }

    // Per-drive query page caches live on each LiveIndex; the idle/activity release paths clear them
    // through UsnIndexer.ClearCaches. This no-arg hook remains for callers that only hold the
    // coordinator -- there is no cross-drive cache here to clear.
    public static void ClearCaches()
    {
    }

    public static void ClearCaches(
        Dictionary<string, LiveIndex> recordIndexes,
        object lockObj,
        bool keepSingleCharacterPages = false)
    {
        LiveIndex[] drives;
        lock (lockObj)
        {
            drives = recordIndexes.Values.ToArray();
        }
        foreach (var drive in drives)
        {
            if (keepSingleCharacterPages)
                drive.RetainSingleCharacterSearchPages();
            else
                drive.SearchPages.Clear();
        }
    }

    public static int TouchSingleCharacterSearchPages(
        Dictionary<string, LiveIndex> recordIndexes,
        object lockObj)
    {
        LiveIndex[] drives;
        lock (lockObj)
        {
            drives = recordIndexes.Values.ToArray();
        }

        return drives.Sum(drive => drive.TouchSingleCharacterSearchPages());
    }
}
