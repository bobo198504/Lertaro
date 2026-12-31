# 更新日志

<!--
格式：一条一行、符号标性质、中英双份、外层用代码块包住。
符号：* 核心功能　+ 小功能添加　# 修复。只写"改了什么"。
-->

## v5.15.4.1

## 更新内容

上游：
```
# 修复退出、重启或睡眠恢复后服务钩子偶发没有正常启动
# 优化中文输入法候选阶段的搜索框预览
# 修复内联搜索结果滚动后的显示条数
# 优化设置搜索长列表的流畅度
# 修复资源管理器多个标签页的文件夹识别
# 修复安装程序修改 PATH 后没有及时通知系统
+ 支持查看文件占用空间，并可在空间分析中切换
+ 支持 Arke 的快速导航、收藏、命令和结果操作
```

本fork：
```
# 优化开机和睡眠恢复后的搜索流畅度
# 修复开机偶尔出现常驻内联搜索框
# 将图片型 PDF 的无文字提取结果从警告降为普通记录
# 修复 Arke 快速跳转默认落到固定标签
+ 右键类型文字可展开类型转盘，滚轮或点击即可切换
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 文件对话框不自动弹出内联搜索卡片
+ 不提供快速启动面板
+ 不提供快速面板
+ 自动更新只检查本仓库的发行
```

## What's changed

Upstream:
```
# Keeps the service hook startup reliable after exit, restart, or sleep resume
# Improves search-box previews while an IME candidate is being composed
# Fixes inline search result limits after scrolling
# Improves Settings search responsiveness for long lists
# Recognizes every Explorer tab when collecting open folders
# Notifies Windows promptly after the installer changes PATH
+ Shows Size on disk for indexed files and lets Space Analyzer switch to it
+ Adds Arke quick navigation, favorites, commands, and result actions
```

This fork:
```
# Improves search responsiveness after startup and sleep resume
# Fixes an occasional embedded search box left visible after startup
# Treats image-only PDFs without extractable text as ordinary information instead of warnings
# Fixes Quick Switch in Arke landing on a fixed tab
+ Adds a type wheel to quick search with wheel and click switching
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Does not open inline search automatically in file dialogs
+ Does not provide the Quick Launch panel
+ Does not provide the Quick Panel
+ Auto-update only checks this repository's releases
```

## v5.14.9.1

## 更新内容

上游：
```
# 修复 FAT32/exFAT 移动盘因文件变化频繁重写整个索引
# 保留磁盘扫描期间发生的文件变化，避免漏索引
# 修复空闲压缩失败、快照保存失败和交接失败后的索引恢复
# 隔离不可用索引，避免影响搜索、目录浏览、元数据和最近文件
# 修复磁盘停止、重启和日志恢复时漏掉必要的重建
# 修复锁定磁盘恢复可读后没有重新开始索引
# 修复 USN 元数据读取失败后反复重放同一批变化
# 优化网络共享中断、目录读取失败时的索引保留和磁盘监视稳定性
# 修复即时结果和网址错误进入文件类型筛选
# 修复菜单重复分组显示
# 优化原生菜单圆角
# 优化搜索框 Logo 状态显示
+ LocalSend 支持直接粘贴文件、文件夹和图片，无需生成临时文件
```

本fork：
```
# 优化开机和睡眠恢复后的搜索流畅度
# 修复开机偶尔出现常驻内联搜索框
# 将图片型 PDF 的无文字提取结果从警告降为普通记录
+ 右键类型文字可展开类型转盘，滚轮或点击即可切换
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 文件对话框不自动弹出内联搜索卡片
+ 不提供快速启动面板
+ 不提供快速面板
+ 自动更新只检查本仓库的发行
```

## What's changed

Upstream:
```
# Stops FAT32/exFAT drives from rewriting the whole index for every file change
# Keeps file changes made while a drive is being scanned
# Recovers indexes after idle compaction, snapshot write, and hand-off failures
# Isolates unusable indexes from search, folder browsing, metadata, and recent files
# Preserves required rebuilds when a drive stops, restarts, or recovers its journal
# Restarts indexing when a locked volume becomes readable again
# Prevents repeated USN metadata replay after read failures
# Preserves indexes and stabilizes disk monitoring when network shares or directory reads fail
# Keeps instant results and web addresses out of file-type filters
# Collapses duplicate menu group headings
# Uses DWM rounded corners for native menu popups
# Improves search-box logo state display
+ LocalSend can paste files, folders, and images directly without temporary files
```

This fork:
```
# Improves search responsiveness after startup and sleep resume
# Fixes an occasional embedded search box left visible after startup
# Treats image-only PDFs without extractable text as ordinary information instead of warnings
+ Adds a type wheel to quick search with wheel and click switching
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Does not open inline search automatically in file dialogs
+ Does not provide the Quick Launch panel
+ Does not provide the Quick Panel
+ Auto-update only checks this repository's releases
```

## v5.13.3.8

## 更新内容

上游：
```
本版无新增上游发行
```

本fork：
```
# 优化云文件显示，避免打开文件时触发下载
# 优化离线快捷方式处理，减少搜索等待
# 优化开机和睡眠恢复后的单字搜索流畅度
# 修复开机偶尔出现常驻内联搜索框
+ 右键类型文字可展开类型转盘，滚轮或点击即可切换
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
```

## What's changed

Upstream:
```
No new upstream release in this build
```

This fork:
```
# Avoids downloading cloud-only files just to display search results
# Reduces search waits caused by offline shortcuts
# Improves one-character search responsiveness after startup and sleep resume
# Fixes an occasional embedded search box left visible after startup
+ Adds a type wheel to quick search with wheel and click switching
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
```

## v5.13.3.7

## 更新内容

上游：
```
本版无新增上游发行
```

本fork：
```
# 优化云文件显示，避免打开文件时触发下载
# 优化离线快捷方式处理，减少搜索等待
# 优化开机和睡眠恢复后的单字搜索流畅度
# 修复开机偶尔出现常驻内联搜索框
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
```

## What's changed

Upstream:
```
No new upstream release in this build
```

This fork:
```
# Avoids downloading cloud-only files just to display search results
# Reduces search waits caused by offline shortcuts
# Improves one-character search responsiveness after startup and sleep resume
# Fixes an occasional embedded search box left visible after startup
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
```

## v5.13.3.6

## 更新内容

上游：
```
本版无新增上游发行
```

本fork：
```
+ 优化搜索结果显示和动态排序
+ 优化快速搜索的结果加载和滚动体验
+ 优化快速搜索和类型切换流畅度
+ 优化历史搜索和左侧优先排序
+ 优化快捷方式和源结果的重复显示
+ 优化首次搜索的等待时间
+ 优化设置页打开和切换的流畅度
+ 输入 host 或 hosts 时可直接编辑系统 HOSTS
+ 每个类型最多显示 3 条历史结果，其余按设置的顺序显示
+ 精简托盘右键菜单
# 优化搜索速度、缓存和内存使用
# 简化历史记录
# 合并重复的应用入口
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
```

## What's changed

Upstream:
```
No new upstream release in this build
```

This fork:
```
+ Improves result display and dynamic ordering
+ Improves quick-search result loading and scrolling
+ Improves quick-search and type-switching smoothness
+ Improves history search and left-edge ordering
+ Reduces duplicate source and shortcut results
+ Reduces the wait on the first search
+ Keeps Settings responsive while opening and switching pages
+ Lets you edit the system HOSTS file by typing host or hosts
+ Shows at most three history results per type, with the rest following your configured order
+ Simplifies the tray menu
# Improves search speed, cache and memory use
# Simplifies history
# Merges duplicate application entries
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
```

## v5.13.3.2

## 更新内容

上游：
```
本版无新增上游发行
```

本fork：
```
* 保留 fork 的左侧优先、历史权重和常用便携应用召回排序
* 名称索引保留 128 位字符掩码，并只扫描查询实际使用的掩码半区
* 连续前缀命中继续直接复用精确前缀计分
* 已确认历史关联支持最多 2 条弱关联召回，并保持在直接命中之后
# 结果目录刷新的订阅改为停顿后合并，避免首个搜索词与目录订阅抢处理
# 完整窗口只在结果发生创建、删除、重命名或移动时实时刷新
# 完整窗口结果监听只跟随结果头部，避免大结果集拖慢稳定后的界面
# Everything 文件夹总大小复用父目录的递归大小结果
# 完整窗口首屏只返回 200 条，滚动接近底部时继续加载
# 完整窗口类型切换改为按新条件重新搜索，多选类型按并集合并
# 快速搜索与完整窗口互相切换时停止离开窗口的搜索
+ 完整窗口的大小列显示文件夹递归大小
+ 完整窗口类型搜索包含与快速搜索同源的设置、应用等插件结果
+ 快速和内联搜索的非文件候选在一次查询的中间帧之间复用
+ 文件匹配缓存同时复用规范化路径
# 多词查询的路径兜底改为一次扫描名称表
# 超大目录的外部文件夹大小查询跳过逐项权限打开
+ Directory Opus 大目录大小使用目录专用紧凑响应并在短时内复用
+ Everything 兼容层缓存父目录的子文件夹大小并合并并发加载
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
```

## What's changed

Upstream:
```
No new upstream release in this build
```

This fork:
```
* Keeps the fork's left-edge-first ranking, history weighting and portable-app recall
* Keeps the 128-bit name mask and scans only the mask half the query actually needs
* Contiguous prefix hits continue to reuse exact-prefix scoring
* Confirmed query associations add at most two weak recalls, always after direct matches
# Coalesces the result-folder refresh subscription after a pause, so the first keystroke does not race it
# Refreshes full-window results only for create, delete, rename and move changes
# Limits full-window result watching to the leading rows, so large result sets do not slow settled UI updates
# Reuses the parent-directory recursive size answer for Everything folder-size requests
# Returns 200 rows in the full window first and loads more near the bottom
# Re-searches the selected result types instead of filtering only the loaded page, with multi-select as a union
# Stops the search from the window being left when switching between quick and full search
+ Shows recursive folder sizes in the full-window size column
+ Includes settings and application plugin rows from the quick-search providers in full-window type searches
+ Reuses non-file candidates across intermediate frames of one quick or inline query
+ Reuses normalized paths together with cached file matches
# Scans the name table once instead of once per term for the multi-term path fallback
# Skips per-row access probes for external folder-size queries in very large directories
+ Uses a directory-only compact response and a short-lived cache for large Directory Opus size columns
+ Caches parent-directory child sizes and coalesces concurrent loads in the Everything compatibility layer
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
```

## v5.13.3.1

## 更新内容

上游：
```
+ feat(settings): add clear-invalid action for favorites and folder cascader
# fix(search): refresh full results after filesystem changes
# fix(search): watch result folders instead of drive roots
# fix(search): keep viewport when refreshing the same query
# fix(search): retry a refresh that a running search deferred
# fix(inline-search): hand the foreground back to the host when the card parks
# fix(shell): give delete, paste and rename an owner window
# fix(inline-search): report an executed result to the adapter hook
# docs(comments): drop empty adjectives from doc comments
# docs: remove AI-flavored phrasing from docs and app strings
```

本fork：
```
* 保留 fork 的左侧优先、历史权重和常用便携应用召回排序
* 名称索引保留 128 位字符掩码，并只扫描查询实际使用的掩码半区
* 连续前缀命中继续直接复用精确前缀计分
* 已确认历史关联支持最多 2 条弱关联召回，并保持在直接命中之后
# 结果目录刷新的订阅改为停顿后合并，避免首个搜索词与目录订阅抢处理
# 完整窗口只在结果发生创建、删除、重命名或移动时实时刷新
# 完整窗口结果监听只跟随结果头部，避免大结果集拖慢稳定后的界面
# Everything 文件夹总大小复用父目录的递归大小结果
+ 完整窗口的大小列显示文件夹递归大小
+ 快速和内联搜索的非文件候选在一次查询的中间帧之间复用
+ 文件匹配缓存同时复用规范化路径
# 多词查询的路径兜底改为一次扫描名称表
# 超大目录的外部文件夹大小查询跳过逐项权限打开
+ Directory Opus 大目录大小使用目录专用紧凑响应并在短时内复用
+ Everything 兼容层缓存父目录的子文件夹大小并合并并发加载
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
```

## What's changed

Upstream:
```
+ feat(settings): add clear-invalid action for favorites and folder cascader
# fix(search): refresh full results after filesystem changes
# fix(search): watch result folders instead of drive roots
# fix(search): keep viewport when refreshing the same query
# fix(search): retry a refresh that a running search deferred
# fix(inline-search): hand the foreground back to the host when the card parks
# fix(shell): give delete, paste and rename an owner window
# fix(inline-search): report an executed result to the adapter hook
# docs(comments): drop empty adjectives from doc comments
# docs: remove AI-flavored phrasing from docs and app strings
```

This fork:
```
* Keeps the fork's left-edge-first ranking, history weighting and portable-app recall
* Keeps the 128-bit name mask and scans only the mask half the query actually needs
* Contiguous prefix hits continue to reuse exact-prefix scoring
* Confirmed query associations add at most two weak recalls, always after direct matches
# Coalesces the result-folder refresh subscription after a pause, so the first keystroke does not race it
# Refreshes full-window results only for create, delete, rename and move changes
# Limits full-window result watching to the leading rows, so large result sets do not slow settled UI updates
# Reuses the parent-directory recursive size answer for Everything folder-size requests
+ Shows recursive folder sizes in the full-window size column
+ Reuses non-file candidates across intermediate frames of one quick or inline query
+ Reuses normalized paths together with cached file matches
# Scans the name table once instead of once per term for the multi-term path fallback
# Skips per-row access probes for external folder-size queries in very large directories
+ Uses a directory-only compact response and a short-lived cache for large Directory Opus size columns
+ Caches parent-directory child sizes and coalesces concurrent loads in the Everything compatibility layer
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
```

## v5.13.1.2

## 更新内容

上游：
```
本版无新增上游发行
```

本fork：
```
* 保留 fork 的左侧优先、历史权重和常用便携应用召回排序
* 名称索引保留 128 位字符掩码，并只扫描查询实际使用的掩码半区
* 连续前缀命中继续直接复用精确前缀计分
* 已确认历史关联支持最多 2 条弱关联召回，并保持在直接命中之后
# 修复完整窗口结果在文件重命名、移动和删除后不实时刷新的问题（Lertaro/Lertaro#525）
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
```

## What's changed

Upstream:
```
No new upstream release in this version
```

This fork:
```
* Keeps the fork's left-edge-first ranking, history weighting and portable-app recall
* Keeps the 128-bit name mask and scans only the mask half the query actually needs
* Contiguous prefix hits continue to reuse exact-prefix scoring
* Confirmed query associations add at most two weak recalls, always after direct matches
# Refreshes full-window results after files and folders are renamed, moved or deleted (Lertaro/Lertaro#525)
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
```

## v5.13.1.1

## 更新内容

上游：
```
# fix(quicknav): fix quick nav win on explorer new tab
# chore(update): gitlab download with token
# chore: remove min release limit for gitlab
```

本fork：
```
* 保留 fork 的左侧优先、历史权重和常用便携应用召回排序
* 名称索引保留 128 位字符掩码，并只扫描查询实际使用的掩码半区
* 连续前缀命中继续直接复用精确前缀计分
* 已确认历史关联支持最多 2 条弱关联召回，并保持在直接命中之后
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
```

附：
```
本版同时纳入上游 v5.12.12 的查询页缓存合并与后续释放、保留行预算修复；上游 v5.12.11 尚未单独发布，但其窗口修复已包含在代码中。
```

## What's changed

Upstream:
```
# fix(quicknav): fix quick nav win on explorer new tab
# chore(update): gitlab download with token
# chore: remove min release limit for gitlab
```

This fork:
```
* Keeps the fork's left-edge-first ranking, history weighting and portable-app recall
* Keeps the 128-bit name mask and scans only the mask half the query actually needs
* Contiguous prefix hits continue to reuse exact-prefix scoring
* Confirmed query associations add at most two weak recalls, always after direct matches
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
```

Note:
```
This build includes the v5.12.12 query-page-cache merge and its release/row-budget follow-up. The v5.12.11 window fixes are also present although that tag has no separate GitHub release.
```

## v5.12.10.1

## 更新内容

上游：
```
# test(hook): keep the abandoned-read budget test out of the parallel run
# fix(updater): retry a transient 1061 once even without a retry budget
# deps: update lunar-csharp
# docs(search): document offline drive recovery and network scan behavior
# fix(tree-builder): reuse unchanged directories and retry transient enumeration
# fix(network-drive): reconcile offline watchers without blocking removal
# fix(drive-maintenance): cancel stale rebuild work before queueing
# fix(drive-monitor): await monitor shutdown and isolate stale callbacks
# fix(quick-nav): reject invalid triggers and parked dialog owners
# fix(quick-launch): retain displayed icons while refreshed rows reload
# fix(quick-launch): skip cache cleanup from superseded hides
# docs(chore): remove unused and add new
# docs(search): record performance audits and reproducible comparisons
# perf(search): avoid boxing metadata keys in query token sorts
# fix(search): cancel superseded work and reuse query match evidence
# perf(search): avoid redundant sidebar renders and collection resets
# fix(search): scope and refresh live directory scan caches
# fix(search): enforce index filters and cancel stale refinement
# fix(search): make bounded ranking deterministic for equal keys
# fix(fzf): normalize both sides in case-insensitive matching
# fix(diagnostics): dedupe plugin loads and correct watcher log levels
# perf(search): classify category filters once per unique
# perf(search): shortcut single-character fuzzy matching
# fix(ipc): report a dropped hook command at Warn
# fix(file-dialog): drive the folder picker modern apps actually show
```

本fork：
```
* 保留 fork 的左侧优先、历史权重和常用便携应用召回排序
* 名称索引保留 128 位字符掩码，并只扫描查询实际使用的掩码半区
* 连续前缀命中继续直接复用精确前缀计分
* 已完成查询页按索引版本、别名查询版本、分类、目录、文件过滤和完整请求语义缓存
* 缓存捕获和回放复制结果对象，调用方修改结果不会污染后续查询
* 已确认历史关联支持最多 2 条弱关联召回，并保持在直接命中之后
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
```

## What's changed

Upstream:
```
# test(hook): keep the abandoned-read budget test out of the parallel run
# fix(updater): retry a transient 1061 once even without a retry budget
# deps: update lunar-csharp
# docs(search): document offline drive recovery and network scan behavior
# fix(tree-builder): reuse unchanged directories and retry transient enumeration
# fix(network-drive): reconcile offline watchers without blocking removal
# fix(drive-maintenance): cancel stale rebuild work before queueing
# fix(drive-monitor): await monitor shutdown and isolate stale callbacks
# fix(quick-nav): reject invalid triggers and parked dialog owners
# fix(quick-launch): retain displayed icons while refreshed rows reload
# fix(quick-launch): skip cache cleanup from superseded hides
# docs(chore): remove unused and add new
# docs(search): record performance audits and reproducible comparisons
# perf(search): avoid boxing metadata keys in query token sorts
# fix(search): cancel superseded work and reuse query match evidence
# perf(search): avoid redundant sidebar renders and collection resets
# fix(search): scope and refresh live directory scan caches
# fix(search): enforce index filters and cancel stale refinement
# fix(search): make bounded ranking deterministic for equal keys
# fix(fzf): normalize both sides in case-insensitive matching
# fix(diagnostics): dedupe plugin loads and correct watcher log levels
# perf(search): classify category filters once per unique
# perf(search): shortcut single-character fuzzy matching
# fix(ipc): report a dropped hook command at Warn
# fix(file-dialog): drive the folder picker modern apps actually show
```

This fork:
```
* Keeps the fork's left-edge-first ranking, history weighting and portable-app recall
* Keeps the 128-bit name mask and scans only the mask half the query actually needs
* Contiguous prefix hits continue to reuse exact-prefix scoring
* Completed pages are cached by index, alias-query, category, directory, file-filter and full request semantics
* Cache capture and replay copy results, so caller decoration cannot pollute later queries
* Confirmed query associations add at most two weak recalls, always after direct matches
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
```

附：
```
上游 v5.12.10 提供有效的 ECDSA 便携包签名；本 fork 本次发行使用 unsigned 占位签名，自动更新会拒绝，需手动下载替换。
本版同时纳入上游 main 中尚未随 v5.12.11 发版的两个 Alt+Tab 窗口修复。
```

Note:
```
Upstream v5.12.10 provides valid ECDSA portable-package signatures; this fork's current assets use unsigned placeholders, so automatic updates reject them and users must replace them manually.
This build also includes the two Alt+Tab window fixes currently on upstream main but not yet released as v5.12.11.
```

## v5.12.9.3

## 更新内容

上游：
```
本版无新增上游发行
```

本fork：
```
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
# 查询页缓存跟随别名 provider 的查询版本失效
# 缓存捕获和回放都复制结果对象，调用方修改结果不会污染后续查询
# 过期缓存条目在下一次缓存操作时移除，并保留 128 × 1024 行的硬上限
# 相关历史支持当前查询延伸较短旧关键词
# 相关历史先执行目录、优先级、可达性和去重，再选择最多 2 条候选
# 相关历史始终保持在弱历史尾部
```

## What's changed

Upstream:
```
No new upstream release in this build
```

This fork:
```
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
# Cached pages now follow the alias providers' query revision
# Cache capture and replay copy result objects, so caller decoration cannot pollute later queries
# Expired entries are removed on the next cache operation, with a hard 128 × 1024 row ceiling
# Related history supports a current query extending a shorter stored keyword
# Related history applies scope, priority, reachability and deduplication before selecting two candidates
# Related history always remains in the weak history tail
```

## v5.12.9.2

## 更新内容

上游：
```
本版无新增上游发行
```

本fork：
```
* 引擎沿用单字符一次扫描、连续前缀计分和 128 位字符掩码
* 已完成查询页按索引版本、分类、目录、文件过滤和完整请求语义缓存
* H3/H5 历史在匹配位置相同时优先于结果类型，快速窗口保留 8 个 H5、20 个 H3 名额
* 高频历史路径在全局候选截断前补入，便携应用可直接出现在单字结果
* 已确认历史关联支持最多 2 条弱关联召回，并保持在直接命中之后
+ 保留鼠标平滑滚动
+ 保留自定义应用搜索目录
+ 自动更新只检查本仓库的发行
# 查询页缓存正确回放空页和未满完成页，并区分截断页与完整页
# 缓存键区分精确/模糊、运算符优先级和禁用别名插件
# 大小写不敏感匹配同时归一化查询与候选文本
# 撤销不成立的连续输入候选前沿，避免拼音别名导致漏结果
# 相关历史召回遵守文件过滤目录并始终进入弱历史尾部
# 修复插件架构不一致导致部分插件无法加载
```

## What's changed

Upstream:
```
No new upstream release in this build
```

This fork:
```
* Keeps single-pass single-character matching, contiguous-prefix scoring and the 128-bit character mask
* Completed pages are cached by index revision, category, directory, file filter and full request semantics
* H3/H5 history outranks result type at equal match placement, with 8 H5 and 20 H3 slots in the quick window
* High-use history paths are injected before the global candidate cut, so portable apps can appear from one-letter queries
* Confirmed query associations add at most two weak related recalls, always after direct matches
+ Keeps the smooth wheel scrolling
+ Keeps custom app search folders
+ Auto-update only checks this repository's releases
# Cached query pages safely replay empty and underfull completed pages, and distinguish truncated captures
# Cache keys separate exact/fuzzy mode, operator precedence and disabled alias providers
# Case-insensitive matching normalizes both the query and candidate text
# Removed the unsound typed-query candidate frontier, which could miss results through pinyin aliases
# Related-history recall now honours file-filter folders and always stays in the weak history tail
# Fixed plugin architecture mismatches that prevented some plugins from loading
```

## v5.12.9.1

## 更新内容

上游：
```
+ 同步上游 v5.12.9
```

本fork：
```
* 单字符匹配改为一次扫描，低延迟路径不再填充整段中间数组
* 连续前缀匹配直接复用精确前缀计分
* `a -> ap -> ape` 连续输入复用上一轮候选前沿
* 已完成查询页按索引版本、目录、文件过滤和分类缓存
* 分类过滤按 unique name 只判断一次
* 高频历史路径在全局候选截断前补入，Apex 等便携应用可直接出现在单字结果
* H3/H5 历史在匹配位置相同时优先于结果类型，快速窗口保留 8 个 H5、20 个 H3 名额
* 已确认历史关联支持最多 2 条弱关联召回，并保持在直接命中之后
* 启动预热补上 z、n 两个高频问题字母
* 保留鼠标平滑滚动和自定义应用搜索目录
# 修复引擎未就绪状态误拦普通关键字查询
# 插件 DLL 重复扫描导致 Assembly 已加载错误
# FileSystemWatcher 正常启动被误报为黄色 Warn
```

## What's changed

Upstream:
```
+ Sync upstream v5.12.9
```

This fork:
```
* Single-character matching now uses one pass instead of filling intermediate arrays
* Contiguous prefix matches reuse exact-prefix scoring
* Typing chains (`a -> ap -> ape`) reuse the previous complete candidate frontier
* Completed pages are cached by index revision, directory, file filter and category
* Category filtering classifies each unique name once
* High-use history paths are injected before the global candidate cut, so portable apps such as Apex appear from one-letter queries
* H3/H5 history outranks result type at equal match placement, with 8 H5 and 20 H3 slots in the quick window
* Confirmed query associations add at most two weak related recalls, always after direct matches
* Startup warm-up now includes z and n
* Keeps smooth wheel scrolling and custom app search folders
# Fixed the index-not-ready gate blocking ordinary keyword searches
# Fixed duplicate plugin loading reporting an Assembly-already-loaded error
# Fixed normal FileSystemWatcher starts being logged as warnings
```

## v5.12.7.1

## 更新内容

上游：
```
+ 设置里说明 hook 够不到提权窗口
# 提权请求不再被普通权限的 hook 应答
# 文件对话框写入被拒时如实报告，不再静默成功
# 精简 make 脚本里的注释
# 补全 GitLab 构建 CI 的文档
# CI 重试修复
# CI 构建二次修复
```

本fork：
```
* 引擎与排序沿用 5.11.1.4（上游 V3 在单键查询上更慢，暂不采用）
+ 保留鼠标平滑滚动（应用侧模型实现，上游已移除）
+ 自动更新只检查本仓库的发行
# 平滑滚动在窗口隐藏后断开帧回调
# 切换语言时插件列表整表替换，不再逐条刷新
```

## What's changed

Upstream:
```
+ Settings now say when the hook cannot reach elevated windows
# An elevated request is no longer answered by an unelevated hook
# A declined write in a file dialog is reported instead of silently succeeding
# Trimmed a comment in the make script
# Finished the GitLab build CI docs
# CI retry fix
# CI build refix
```

This fork:
```
* Engine and ranking stay on 5.11.1.4 (upstream V3 is slower on single-key queries, not adopted yet)
+ Keeps the smooth wheel scrolling, driven by the app-side model that upstream removed
+ Auto-update only checks this repository's releases
# Smooth scrolling drops its frame callback once the window is hidden
# The plugin list swaps wholesale on a language change instead of re-adding row by row
```

## v5.12.6.1

## 更新内容

上游：
```
# CI 重试修复
```

本fork：
```
* 引擎与排序沿用 5.11.1.4（上游 V3 在单键查询上更慢，暂不采用）
+ 保留鼠标平滑滚动（应用侧模型实现，上游已移除）
+ 自动更新只检查本仓库的发行
# 平滑滚动在窗口隐藏后断开帧回调
# 切换语言时插件列表整表替换，不再逐条刷新
```

附：
```
上游临时切换到 GitLab，本仓库仍以 GitHub 为主线，GitLab 作为备用跟进点。
```

## What's changed

Upstream:
```
# CI retry fix
```

This fork:
```
* Engine and ranking stay on 5.11.1.4 (upstream V3 is slower on single-key queries, not adopted yet)
+ Keeps the smooth wheel scrolling, driven by the app-side model that upstream removed
+ Auto-update only checks this repository's releases
# Smooth scrolling drops its frame callback once the window is hidden
# The plugin list swaps wholesale on a language change instead of re-adding row by row
```

Note:
```
Upstream temporarily moved to GitLab; this repository still follows GitHub as the main line, with GitLab kept as a backup.
```

## v5.12.2.5

## 更新内容

```
* 一级缓存移除（缓存页与索引不同步，刚建好的文件会搜不到）
+ 保留鼠标平滑滚动
+ 自动更新只检查本仓库的发行
+ 预览文本支持 UTF-16 与 GBK 编码
# 平滑滚动在窗口隐藏后断开帧回调
# 卷句柄被占用时无法安全移除驱动器
# 行不再是被打开的文件夹时名字单元格未归位
# 切换语言时插件列表整表替换
```

## What's changed

```
* The first-level page cache is removed (a cached page could disagree with the index, so a file created moments ago was missing)
+ Keeps the smooth wheel scrolling
+ Auto-update only checks this repository's releases
+ Text preview supports UTF-16 and GBK as well as UTF-8
# Smooth scrolling drops its frame callback once the window is hidden
# A held volume handle no longer blocks a safe removal
# The name cell returns when a row stops being an opened folder
# The plugin list swaps wholesale on a language change
```

## v5.12.2.4

## 更新内容

```
* 历史只在打开过五次以上时参与跨段比较，越常用越靠前；低频历史不再压过匹配质量
```

## What's changed

```
* History crosses the match layer only from five opens upward, and the more-used row comes first; a path opened once no longer outranks a name that starts with the query
```


## v5.12.2.3

## 更新内容

```
* 恢复 5.11.1.4 的搜索与排序引擎（上游新引擎在单键查询上明显更慢，暂不采用）
* 历史记录与应用类型参与排序，常用项与所选类型排到前面
* 分类标签采用上游最新的九类，新增「压缩包」
+ 设置里的标签栏选项：可隐藏类型过滤栏、可记住上次分类、可自定义循环切换键
+ 一级缓存：已取尽的页与空结果一并缓存，命中窗口延长到十分钟，重启后从磁盘恢复
+ 128 位字符掩码，宽泛查询的预筛更快
+ 快速窗首帧等一帧再画、渲染提到普通优先级、一行即可首屏
+ 设置窗先显示再填内容，插件页一次性填装并在打开时预加载
+ 热键启动失败后的重试间隔从 5 秒缩短到 0.5 秒
# 快速切换不再因后台持锁丢掉按键
# 插件列表不再逐条刷新导致首次进入闪烁
  # 分类标签的下划线一开始就在正确位置，不再滑进来
```

## What's changed

```
* Restores the 5.11.1.4 search and ranking engines (the newer one is noticeably slower on single-key queries, so it is not adopted yet)
* History and result type take part in ranking, so what is used often and the chosen type come first
* The category filters follow upstream's latest set of nine, adding Archives
+ Filter-bar options in Settings: hide the type filter bar, remember the last category, choose the cycle key
+ Page cache: pages that ran out of matches and empty results are cached too, entries live ten minutes, and they are restored from disk after a restart
+ 128-bit character masks, a faster prefilter for broad queries
+ The quick window waits one extra frame before its first paint, renders at normal priority, and paints from a single row
+ The Settings window appears before its content fills in; the plugin page is filled in one pass and preloaded when the window opens
+ The hotkey launch retry interval drops from 5 s to 0.5 s
# Quick Switch no longer drops a keystroke because a background thread holds the lock
# The plugin list no longer re-lays itself out once per row on first visit
  # The category underline starts in the right place instead of sliding in from a stale one
```

## v5.11.1.4

## 更新内容

```
* 各分类标签在整行内等宽分布
+ 标签间的分隔线只出现在中间，首尾不再留空
+ 分类标签默认显示在搜索框下方，位置改为参数控制
# 匹配质量先于降权段比较，散落的匹配不再排在连续匹配之前
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
* The category filters spread evenly across the row
+ The pipes between filters only appear between them, with no extra gap at either end
+ The category filter bar sits under the search box by default, with its position driven by a parameter
# Match quality is compared before the demotion section, so a scattered match no longer outranks a contiguous one
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.11.1.3

## 更新内容

```
* 快速搜索可用 Tab / Shift+Tab 循环切换分类标签
+ 分类标签在结果出现时显示，没有结果时隐藏，并移到列表下方
# 同一程序的多个快捷方式合并为一条，不再一个应用占多行
# 搜索 lnk 时不合并，便于查看全部快捷方式
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
* The quick window cycles its category filters with Tab and Shift+Tab
+ The category bar appears with the results, stays hidden when there are none, and sits under the list
# Several shortcuts to one program collapse into a single row
# Searching for lnk skips that collapse, so every shortcut can be seen
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.11.1.2

## 更新内容

```
* 快速搜索新增分类筛选：全部、文件夹、应用、设置、文档、图片、音频、视频
+ 引擎按分类检索，切到某一类时返回该类的全部命中，不再被综合排序挤出
# 修复类型顺序排在匹配质量之后才比较，用户设置的类型先后被忽略
# 修复系统设置项被归入应用分类
# 修复分类结果被重复过滤而丢失行
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
* The quick window gains category filters: all, folders, applications, settings, documents, images, audio, video
+ The engine searches by category, so a filter returns every match of that kind instead of being crowded out by the combined ranking
# Fixed the type order being compared only after match quality, which ignored the order the user set
# Fixed system settings entries being filed under applications
# Fixed category results being filtered twice and losing rows
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.11.1.1

## 更新内容

```
# 排序改为命中位置优先：左侧、连续、覆盖率决定顺序，使用次数与类型排在其后
# 修复常用文件被当作纯历史行而丢失命中位置，排在只在中段匹配的名字之后
# 修复应用结果从别名取匹配位置，与文件行不在同一标准上比较
# 历史权重改为以打开次数为主，时间只占很小比例且不会归零
# 拼音读音不再自带权重，匹配方式不参与排序
* 同名快捷方式被去重，其打开次数转移给目标文件
+ 内联搜索可用单个字母通过拼音首字母命中中文名
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
# Ranking orders by match position first: left edge, contiguity and coverage decide, usage and type order follow
# Fixed a frequently used file losing its match position after being flagged history-only, which sorted it below names the query only touched mid-word
# Fixed applications taking their match position from an alias, so they were compared on a different key than file rows
# History weight now follows the open count, with time trimming only a small share and never retiring a habit
# Pinyin readings no longer carry weight of their own, so how a row was reached does not order it
* Same-named shortcuts are de-duplicated and their opens move onto the target
+ The inline card reaches han-character names from a single letter through the initials spelling
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.10.0.3

## 更新内容

```
# 合并上游对查询缓存的加固：缓存页面挂在产生它的索引上、单页上限 512 行、按请求长度裁剪
# 修复索引预热存下的页面比客户端请求短而被拒绝，导致预热没有生效
# 修复服务在开机时启动失败后不再重试，需要手动去设置里启动
# 修复结果列表在非流式来源替换后仍沿用上一次的刷新判断
* 移除未接入任何路径的持久化结果缓存，不再向用户目录写文件
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
# Merged upstream hardening of the query page cache: a page belongs to the index that produced it, is capped at 512 rows and is trimmed to the request
# Fixed the index warm-up storing pages shorter than the client asks for, which made the warm-up a no-op
# Fixed the service not retrying after a failed start at boot, which needed a manual start from settings
# Fixed the result list keeping the previous refresh decision after a non-streamed replacement
* Removed the persisted result cache that nothing read, so nothing writes to the user profile any more
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.10.0.2

## 更新内容

```
# 修复 Directory Opus 弹出右键菜单时内联搜索抢走按键，导致菜单快捷键失效
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
# Fix inline search taking keys while a Directory Opus context menu is open, which broke the menu's own shortcuts
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.10.0.1

## 更新内容

```
* 合并上游 v5.10.0
* 排序改为：收藏/搜过 → 类型顺序 → 左侧位置 → 覆盖率 → 历史次数 → 索引规则 → 最近文件（同类型内优先）→ 其余匹配质量
* 搜索结果支持像素级平滑滚动
# 修复内联搜索无法用拼音首字母定位当前目录的文件
# 修复内联搜索结果中文件夹未成组排在文件之前
# 修复重复搜索时结果列表被反复重建造成的闪烁
# 修复窗口隐藏后图标缓存被清空导致的图标空白
# 修复结果行图标缓存键不一致导致的重复加载
# 提升结果列表的渲染速度
# 修复快速搜索第一个字偶尔不显示结果
# 提升重复查询的响应速度
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
* Merged upstream v5.10.0
* Ranked by favorites/searched-before, result type, left position, coverage, history count, index rules, recent files (leading their type), then the remaining match quality
* Smooth pixel-level scrolling for search results
# Fix inline search not locating current-folder files by pinyin initials
# Fix folders not grouping ahead of files in the inline search results
# Fix the result list being rebuilt and flickering on repeated searches
# Fix icons going blank after the search window hides
# Fix duplicate icon loads caused by mismatched cache keys
# Faster result list rendering
# Fix the result list occasionally staying empty on the first keystroke
# Faster response for repeated queries
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```


## v5.9.8.1

## 更新内容

```
* 合并上游 v5.9.8（窗口不透明化、排版圆角与焦点框、内联卡片复用与尺寸、索引规则优先级与统一规则设置页、安装器 CET 修复、右键 logo 居中）
* 排序改为：收藏/搜过 → 类型顺序 → 左侧位置 → 覆盖率 → 历史次数 → 索引规则 → 最近文件（同类型内优先）→ 其余匹配质量
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
* Merged upstream v5.9.8 (opaque window surfaces, typography and focus rectangles, inline card reuse and sizing, index rule priorities with a unified rules editor, installer CET fix, right-click logo to center)
* Ranked by favorites/searched-before, result type, left position, coverage, history count, index rules, recent files (leading their type), then the remaining match quality
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```


## v5.9.7.2

## 更新内容

```
* 排序改为：左侧连续 → 连续度 → 收藏/历史 → 类型顺序 → 覆盖率 → 档位 → 目录优先 → 名字序 → 名字长度
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
* Ranked by left-contiguous hit, contiguity, history, type order, coverage, tier, folder, natural name order, then name length
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```


## v5.9.7.1

## 更新内容

```
* 合并上游 v5.9.7（拼音读音改为实时匹配、读音表按词频、索引快照 v13，剪贴板文本与截图，内联卡片定位与焦点修复）
* 排序改为：左侧连续 → 连续度 → 收藏/历史 → 覆盖率 → 档位 → 类型顺序 → 目录优先 → 名字序 → 名字长度
+ 完整搜索窗也按左侧命中优先排序（形状、时间、深度不再参与）
+ 多词查询保留左侧与覆盖率信号，不再算作连续命中
+ 混拼查询里只有韵母的片段不参与匹配
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
* Merged upstream v5.9.7 (live pinyin reading matching, frequency-ordered reading table, index snapshot v13, clipboard text and screenshots, inline card locate and focus fixes)
* Ranked by left-contiguous hit, contiguity, history, coverage, tier, type order, folder, natural name order, then name length
+ The full search window orders by left-side match position too (shape, recency and depth no longer take part)
+ A spaced query keeps its left-side and coverage signal instead of counting as a contiguous hit
+ A final-only piece no longer takes part in a mixed pinyin query
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.9.6.1

## 更新内容

```
* 合并上游 v5.9.6（拼音简拼与全拼混搜、Everything 目录大小性能、搜索排序与提示、设置与权限修复）
+ 左侧优先恢复为排序的首要匹配键（上游新增的形状、时间、深度不再抢先）
# Ctrl+G 恢复记忆优先：跳到当前在用的文件管理器目录，桌面不算文件管理器
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
* Merged upstream v5.9.6 (mixed pinyin abbreviations and full readings, Everything folder-size performance, search ranking and tips, settings and permissions fixes)
+ Left-side match priority leads the ladder again (upstream's shape, recency and depth keys no longer outrank it)
# Quick Switch prefers the folder you were working in, and the desktop is not a file manager
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.9.1.7

## 更新内容

```
+ 启动后空闲时预热搜索
+ 连续搜索复用历史与收藏候选（一秒内不重算）
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
+ Search is warmed up while the app is idle after startup
+ Consecutive searches reuse the history and favorite candidates for a second
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.9.1.6

## 更新内容

```
# 关于页显示完整的四段版本号
+ 启动后空闲时预热搜索
# 热路径日志不再先拼字符串
+ 快速导航的图标改在渲染线程构建
+ 级联菜单的图标改在渲染线程构建
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
# About shows the full four-part version
+ Search is warmed up while the app is idle after startup
# Hot-path log lines are no longer built before the level check
+ Quick-nav icons are built on the rendering thread
+ Cascade-menu icons are built on the rendering thread
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.9.1.5

## 更新内容

```
# 修复 Quick Switch（Ctrl+G）在应用刚启动、以及开着多个文件管理器窗口时切不过去
# 目录跳转与内联搜索统一按"最后激活的文件管理器目录"判定（桌面不再被当作文件管理器）
+ 内联窗口不再重复显示「上次目录」（Ctrl+G 已经负责跳回上次目录）
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
# Quick Switch (Ctrl+G) works right after the app starts and with several file-manager windows open
# Folder switching and inline search share one "last activated file manager folder" resolution (the desktop is not one)
+ Inline search no longer repeats a "last directory" row (Ctrl+G already jumps back there)
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```

## v5.9.1.4

## 更新内容

```
# 修复 Quick Switch（Ctrl+G）在应用刚启动、以及开着多个文件管理器窗口时切不过去
+ 内联搜索的已打开文件夹按最近激活排序（Ctrl+1 是最新激活的那个窗口）
+ 自动更新只检查本仓库的发行
+ 保留鼠标平滑滚动
```

## What's changed

```
# Quick Switch (Ctrl+G) works right after the app starts and with several file-manager windows open
+ Opened folders in inline search are ordered by most recently activated (Ctrl+1 is the latest window)
+ Auto-update only checks this repository's releases
+ Keeps the smooth wheel scrolling
```
# 更新日志

<!--
格式：一条一行、符号标性质、中英双份、外层用代码块包住。
符号：* 核心功能　+ 小功能添加　# 修复。只写"改了什么"。
-->


## v5.9.1.3

## 更新内容

```
# 搜索恢复原有速度（撤销查询路径上的权限检查，上游 61cfcc1c）
# 快速窗口恢复显示常用项、收藏与开始菜单应用
+ 打字时搜索结果刷新更快（候选项每次搜索只算一遍）
+ 自动更新只检查本仓库的发行
+ 设置里的插件列表首次滚动不再卡一下
+ 保留鼠标平滑滚动
```

## What's changed

```
# Search speed restored (the permission check on the query path is reverted, upstream 61cfcc1c)
# Quick window shows frequently used, favorite and Start Menu entries again
+ Faster result refresh while typing (the candidate rows are built once per search)
+ Auto-update only checks this repository's releases
+ The first wheel scroll over the plugin list no longer stalls
+ Keeps the smooth wheel scrolling
```

## v5.9.1.2

## 更新内容

```
# 修复：Quick Switch（Ctrl+G）跳回文件管理器目录时用的是上一次的路径
+ 保留鼠标平滑滚动
```

## What's changed

```
# Fix: Quick Switch (Ctrl+G) navigated to the previous folder instead of the one the file manager shows
+ Keeps the smooth wheel scrolling
```

## v5.9.1.1

## 更新内容

```
+ 保留鼠标平滑滚动（基线：上游 v5.9.1）
```

## What's changed

```
+ Keeps the smooth wheel scrolling (base: upstream v5.9.1)
```

## v5.9.0.1

## 更新内容

```
* 平滑滚动：模型 3.0 + 应用侧规则（速度预算决定行程、两条轴固定窗口、TopSpeedMul = 1.0）
+ 触控板不缓动，按 TouchpadSpeed 单独降速
+ 设备分类：OS 触摸标记优先，其次按子格幅值的规律性
+ 新增显式标记：命名事件 Local\Lertaro.SmoothScroll.Active，平滑滚动启用期间存在
```

## What's changed

```
* Smooth wheel scrolling: model 3.0 plus the app-side rules (the speed budget sets the travel, two axes
  with fixed windows, TopSpeedMul = 1.0)
+ A touchpad is not eased; it is scaled down by TouchpadSpeed
+ Device classification: the OS touch marker first, then the regularity of the sub-notch magnitudes
+ New explicit marker: the named event Local\Lertaro.SmoothScroll.Active, present while smooth scrolling is on
```

## v5.8.5.1

## 更新内容

```
* 平滑滚动：模型 3.0 + 应用侧规则（速度预算决定行程、两条轴固定窗口、TopSpeedMul = 1.0）
+ 触控板不缓动，按 TouchpadSpeed 单独降速
+ 设备分类：OS 触摸标记优先，其次按子格幅值的规律性
+ 新增显式标记：命名事件 Local\Lertaro.SmoothScroll.Active，平滑滚动启用期间存在
```

## What's changed

```
* Smooth wheel scrolling: model 3.0 plus the app-side rules (the speed budget sets the travel, two axes
  with fixed windows, TopSpeedMul = 1.0)
+ A touchpad is not eased; it is scaled down by TouchpadSpeed
+ Device classification: the OS touch marker first, then the regularity of the sub-notch magnitudes
+ New explicit marker: the named event Local\Lertaro.SmoothScroll.Active, present while smooth scrolling is on
```

## v5.8.4.2

## 更新内容

```
* 平滑滚动改用模型 3.0（收多少发多少，只把时间摊开）
+ 新增应用侧规则：速度预算决定一格走多远、窗口长度由 release 模型决定、缓动形状用应用自己的规则
+ 滚动的接递改成两条轴（单格 / 滚动中），各自固定窗口长度
+ 触控板不缓动，按 TouchpadSpeed 单独降速
+ 新增设备分类：OS 触摸标记优先，其次按子格幅值的规律性
# 修复 App 读不到 machine-settings.json（改由服务经管道提供）
+ 版本号 v5.8.4.2（不高于上游已发布的版本线）
```

## What's changed

```
* Smooth wheel scrolling now uses model 3.0 (take how much, give how much, spread over a stated time)
+ New app-side rules: the speed budget sets how far a notch travels, the release model sets the window
  length, and the payout shape is the app's own
+ The scroll delivery now runs two axes (lone / rolling), each with a fixed window length
+ A touchpad is not eased; it is scaled down by TouchpadSpeed
+ New device classification: the OS touch marker first, then the regularity of the sub-notch magnitudes
# Fixed the App being unable to read machine-settings.json (the service hands its copy over the pipe)
+ Version v5.8.4.2 (never above the released upstream line)
```

## v5.8.4.1

## 更新内容

```
* 平滑滚动恢复为应用级缓动（撤销上游"改回原生滚轮"那一版）
+ 甩动速度上限调低（两次各减半）
# 修复 App 读不到 machine-settings.json（当时改由服务经管道提供）
```

## What's changed

```
* Smooth wheel scrolling restored as an app-wide behaviour (upstream's "restore native wheel scrolling" is reverted)
+ The spin's speed ceiling is halved (twice)
# Fixed the App being unable to read machine-settings.json (the service handed its copy over the pipe at the time)
```

## v5.8.2.1

## 更新内容

```
+ 内联搜索：召唤时读实时目录，目录到位后重跑搜索
+ 内联搜索：结果里直接子项靠左命中优先，同位置时目录优先
+ 对话框跟随：打开/保存对话框自动定位到当前文件夹
+ 定位：非资源管理器宿主走它自己的适配器
+ Core 测试工程改用 Microsoft.Testing.Platform
```

## What's changed

```
+ Inline search: reads the live folder when summoned and re-runs the search once it arrives
+ Inline search: a direct child that matches at the left wins, and a folder wins at the same position
+ Dialog follow: an open/save dialog locates to the current folder by itself
+ Locating: a non-Explorer host goes through its own adapter
+ The Core test project runs through Microsoft.Testing.Platform
```
