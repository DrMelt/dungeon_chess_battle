# 构建、运行与导出

## 环境要求

- .NET SDK 10.0。
- Godot 4.8 mono 编辑器。编辑器路径由本地工作区决定，`.vscode/launch.json` 指向工作区外的 `Editors/Godot_v4.8-stable_mono_win64`。

## 构建

在仓库根执行：

```powershell
dotnet build DungeonChessBattle.slnx
```

解决方案包含 Debug、ExportDebug、ExportRelease 与 Release 四个配置。Debug 构建引擎工程时自动构建服务端宿主工程，保证客户端拉起的服务器子进程与当前提交一致。

目标框架、语言版本、可空与文档生成设置以及项目版本在 `Directory.Build.props` 统一声明，包版本在 `Directory.Packages.props` 集中管理。

## 源码运行

### 客户端

用 Godot 编辑器打开 `Source/DungeonChessBattle/Engine/Game`，用户参数段传 `--mod-dir`：

```powershell
<Godot 编辑器> --path Source/DungeonChessBattle/Engine/Game -- --mod-dir <mods 目录>
```

`--mod-dir` 省略时取可执行文件旁的 `mods`。编辑器内运行以工程目录为当前目录，导出后运行以可执行文件所在目录为当前目录。

### 服务器

服务器可作为独立进程运行：

```powershell
dotnet run --project Source/DungeonChessBattle/Server/Host -- --port 10170 --mod-dir <mods 目录>
```

大厅默认端口由大厅协议层声明，当前为 10170。密码、mods 目录与父进程 PID 也接受环境变量传入，环境变量名由网络实体层声明。客户端拉起的服务器使用相同约定。

## mod 接口包

mod 工程需要引用接口包。在仓库根执行：

```powershell
./tools/pack-mod-sdk.ps1
```

脚本把两个引用锚点及其传递闭包打包到 `artifacts/nuget`。mod 工程把该目录登记为 NuGet 源后还原。脚本检查引用闭包，运行时层进入闭包即失败。

## 导出

Godot 导出预设 `Windows Desktop` 输出到仓库外 `GodotExport/win_x64/DungeonChessBattle.Game.exe`。导出产物运行时从可执行文件旁的 `mods` 读取内容，服务器子进程使用同一目录。

服务端宿主单独发布时按常规 .NET 发布命令执行，仓库未提供发布脚本。
