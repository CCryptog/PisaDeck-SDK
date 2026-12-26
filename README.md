# PisaDeck SDK

[PisaDeck 客户端](https://github.com/CCryptog/PisaDeck) 的 .NET 插件契约、模板和开发包。[下载 SDK](https://github.com/CCryptog/PisaDeck-SDK/releases/latest) · [官方插件](https://github.com/CCryptog/PisaDeck-Plugins)

## 制作第一个插件

安装 .NET 10 SDK。下载并解压 SDK，在包含 PisaStarter.csproj 的目录运行 `dotnet build -c Release`。也可在本仓库根目录运行 `dotnet build Starter -c Release`。模板给我方牌库中至少剩余两张的牌加上「多张」标记。

打开客户端「开发者模式」，选择项目的 `bin/Release/net10.0` 文件夹。确认信任后在独立宿主测试抽牌、回手再打、奥秘揭示或空牌表。进行断点调试时可用 IDE 启动 PisaDeck.exe，传入 `--plugin-debug "插件目录的绝对路径" 0`，场景编号从 0 到 4。调试不会写入正式战绩。

## 契约 v1

实现具有无参构造函数的公共类 `PisaDeck.Plugin.IPlugin`。入口和依赖 DLL 与 plugin.json 同级。修改模板时同步更新 id、name、version、author、assembly 和 entryType。id 使用小写英文字母、数字、点、下划线和短横线。contractVersion 设为 1。

| 回调 | 用途 |
| --- | --- |
| Initialize | 获取插件自己的设置目录 |
| OnStart | 初始化本局状态 |
| OnChanged | 处理只读汇总行，返回高亮标记。Area 为 Deck、Friendly 或 Opponent。未知卡牌的 Id 可能为空 |
| OnEnd | 清空本局状态 |
| Shutdown | 程序正常结束时尽力释放资源 |

Mark 按区域和编号匹配牌行，标签建议不超过三个汉字。插件在后台执行，连续快照可能合并。避免阻塞、依赖 UI 线程或假设有完整的出牌时间线。

## 对局统计插件（契约 v2）

在重新编号后的客户端 v0.1.0 中，插件可实现 `IMatchPlugin`，清单中设置 `contractVersion` 为 2。生命周期沿用 v1，更新时调用 `OnMatch(rows, stats)`。旧插件仍按 v1 加载。

- `stats.Drawn` 和 `stats.Played` 分别为双方本局累计抽牌、出牌次数，来自游戏的玩家计数器。换牌进入手牌不会增加抽牌次数。
- `stats.Destroyed` 汇总双方随从死亡数和已识别的武器、地标损毁数。日志缺失时可能偏低。
- `stats.Hand` 仅包含我方已识别手牌，Cost 为可用的日志费用，未知时为空。同名牌可有不同费用。
- 返回 `new Mark(Area.Status, 卡牌编号, 标签)` 在我方浮窗顶部显示卡名及提示。统计为完整快照，可直接计算，无需自行累加。开发者模式的场景 4 可验证抽牌与换牌。

## 安装和分发

打开「插件设置 → 打开插件目录」。每个插件单独创建文件夹，将 plugin.json、入口 DLL 和依赖 DLL 平铺放入。不要分发契约 DLL、用户配置和调试数据库。刷新插件列表后确认信任并启用，重启生效。插件具有当前用户权限，请只运行可信插件。

## 维护者

`Plugin.Abstractions` 是契约的唯一来源。运行 `./tools/package.ps1` 生成离线开发包并独立编译验证。发布版本使用 vX.Y.Z 标签。客户端和官方插件仓库通过 Git 子模块固定版本，发布新版本不会自动改变现有依赖。兼容性变更时需同步更新宿主检查和迁移说明。
