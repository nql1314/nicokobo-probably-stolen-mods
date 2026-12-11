# 正式版解包与证据入口

## 当前适配基线（2026-12-08，北京时间）

- Steam App `4348910` 安装于 `F:/SteamLibrary/steamapps/common/Probably Stolen`。旁边的 `steamapps/appmanifest_4348910.acf` 显示分支 `open_beta`、Build `27211094`。历史正式分支基线为 `100-Rev13 / Build 26525552`，不与 Beta 混称。
- 安装版 `Assembly-CSharp.dll` 为 5,381,896 字节，MVID `08d70b0d-4e1e-445b-925f-c588438dfaca`（REA 元数据证据 `ev_94715506eca5ce3a97e3da32645761c7d4ec43461be10e7b6e73ab9171f3b5e9`）。方法体与常量确认 `VERSION 101-Rev2`、`ModGameVersion.Current = 1.0.1.2`。
- 该构建 `ModScanner.REFUSE_UNSCANNABLE_CAPABILITIES` 为 `true`，`ModTrustList.WORKSHOP_VERIFIED_ONLY_CAPABILITIES` 为 `false`。配套快照在资料库 `probably-stolen-game-data/snapshots/build-27211094/`，`source.json` 与 Steam manifest 的 Build、分支、程序集大小一致，记录 Unity `2021.3.45f2` 和 Mono。换版时重新核对，有缺失就查目标安装版，不套用旧资源数据。

## 按任务读取

以下路径相对目标 Build 解包目录。

- `code/Assembly-CSharp/` 为 ILSpy 反编译文本。依赖查 `ModLoader.cs` 的 `OrderByPrerequisites`、`PrerequisiteAssemblyNames` 和 `ResolveModDependency`。能力与信任查 `ModScanner.cs`、`ModCapability.cs`、`ModTrustList.cs`、`ModSecurityDebug.cs`，Steam 边界查 `ModSteamRules.cs` 和 `ModSteamAuth.cs`。反射与跨 Mod API 查 `ModReflect.cs`、`ModHelper.cs`。钩子和周目时序查 `ModHook.cs`、`PlayerStore.cs` 和实际调用方。
- `localization/` 提供 `en`／`zh` 文本，`resources/monobehaviours/` 提供序列化资源。用该快照的 `resources/errors.json` 核对解析缺口，原始未完整解析对象保存在 `resources/unparsed/`。
- `items.json`、`items_full_list.csv`、`item_values.json` 提供静态物品注册、工厂来源和可确定的基础值，包含未用内容。可获得性、运行时倍率和实际成交价另查实际机制。
- `item_icons.csv` 和 `game-assets/manifest.csv` 提供物品与图片关联、图集和裁剪来源。

剧情整理和完整提取流程分别见游戏资料工作区 probably-stolen-tool 的 `docs/vanilla-story/README.md` 和 `docs/UNPACKING.md`。重新提取时显式使用版本目录与 `--locales en zh`。

## 开发者文档与验证边界

同步 2026-12-08（北京时间）的 `2cc18fa`（101Rev2 Beta Branch Update）。参见[官方中文指南](https://github.com/dragonpan2/probably-stolen-modding/blob/2cc18fa0516c7b80673c6996936dd9102e6523d3/ModdingGuide.zh-CN.md)和[API 变更](https://github.com/dragonpan2/probably-stolen-modding/blob/2cc18fa0516c7b80673c6996936dd9102e6523d3/APIChanges.zh-CN.md)。日志仍标注该批为即将发布；适配依据为实际安装的 Beta 构建。

官方文档、程序集元数据和方法体属于静态证据。普通启用、游戏效果、存档重载及工坊分发需在相应 Build 分别验证。本地构建、安装与发布见[开发说明](../../../docs/DEVELOPMENT.md)和[Steam 发布说明](../../../docs/STEAM_PUBLISHING.md)。
