# VPet CatchTheCursor Fix

**中文** | [English](./README_EN.md)

> VPet「抓光标 / CatchTheCursor」Workshop MOD 的非官方兼容性修复项目。

本项目用于修复旧版 MOD 在新版 VPet 中调用旧 API 时出现的错误：

```text
Method not found:
Boolean VPet_Simulator.Core.IController.get_RePostionActive()
```

新版 VPet 使用：

```text
RePositionActive
```

而旧版 MOD 仍引用：

```text
RePostionActive
```

本仓库提供两种使用方式：

1. **直接下载已经修复好的 DLL 并替换原文件**
2. **自行编译开源 Patcher，从 Steam Workshop 原始 DLL 生成修复版**

---

## 1. 项目说明

原始 MOD：

- 名称：`[Mini-Game] The pet is catching your cursor! / 抓光标`
- Steam Workshop Item ID：`3210888681`
- 原作者：`cccccchara`
- Workshop：<https://steamcommunity.com/sharedfiles/filedetails/?id=3210888681>

已测试环境：

```text
VPet: v1.10.71 x64
Workshop Item ID: 3210888681
MOD DLL: CatchTheMousev1.10.dll
```

本项目目前只处理以下 API 兼容性问题：

```diff
- RePostionActive
+ RePositionActive
```

---

## 2. 修复原理

原始 MOD 中存在以下 .NET MemberReference：

```text
VPet_Simulator.Core.IController::get_RePostionActive()
VPet_Simulator.Core.IController::set_RePostionActive(Boolean)
```

Patcher 使用 `Mono.Cecil` 将它们修改为：

```text
VPet_Simulator.Core.IController::get_RePositionActive()
VPet_Simulator.Core.IController::set_RePositionActive(Boolean)
```

Patcher 不重新编译整个反编译后的 MOD，也不会重新编译 Harmony、MonoMod、Iced 等被合并进原 DLL 的代码，只修改目标程序集中的两个成员引用。

---

# 方法一：直接使用修复后的 DLL

这是最简单的使用方式。

## 1. 下载修复 DLL

从本仓库下载：

```text
prebuilt/CatchTheMousev1.10.dll
```

### 文件校验

当前 `v1.0.0` 修复版：

```text
文件：CatchTheMousev1.10.dll
SHA256：C2114F2941A2843FA5B6160484C41919D1C6BAF37FD8AF17DCCB0A442B8323B2

## 2. 完全退出 VPet

关闭 VPet，并确认任务管理器中没有残留的 VPet 进程。

## 3. 找到 Workshop MOD

MOD 目录结构为：

```text
<Steam根目录>\steamapps\workshop\content\1920960\3210888681\plugin\
```

其中应该存在：

```text
CatchTheMousev1.10.dll
```

例如：

```text
D:\App\Entertainment\steam\steamapps\workshop\content\1920960\3210888681\plugin\CatchTheMousev1.10.dll
```

## 4. 备份原 DLL

PowerShell：

```powershell
$WorkshopDll = "<Steam根目录>\steamapps\workshop\content\1920960\3210888681\plugin\CatchTheMousev1.10.dll"

Copy-Item `
    $WorkshopDll `
    "$WorkshopDll.original.bak" `
    -Force
```

## 5. 替换 DLL

将：

```text
prebuilt/CatchTheMousev1.10.dll
```

复制到：

```text
<Steam根目录>\steamapps\workshop\content\1920960\3210888681\plugin\
```

覆盖原来的：

```text
CatchTheMousev1.10.dll
```

## 6. 启动并测试

重新启动 VPet，然后启用抓光标功能。

如果不再出现：

```text
IController.get_RePostionActive()
```

相关 `Method not found` 错误，则兼容性修复成功。

---

# 方法二：自行编译并 Patch

如果你不希望直接使用预编译 DLL，可以自己编译 Patcher。

## 1. 环境要求

需要：

```text
.NET 9 SDK
Git
```

检查：

```powershell
dotnet --list-sdks
git --version
```

## 2. 克隆仓库
```powershell
git clone https://github.com/WuChangqing1/VPet-CatchTheCursor-Fix.git
cd VPet-CatchTheCursor-Fix
```

## 3. 编译 Patcher

```powershell
cd .\src\VPetApiPatcher

dotnet restore
dotnet build -c Release
```

正常应当生成成功且没有错误。

## 4. 使用 Steam Workshop 原始 DLL 作为输入

确保输入的是 Steam Workshop 下载的原始：

```text
CatchTheMousev1.10.dll
```

不要把已经 Patch 过的 DLL 再作为输入。

## 5. 执行 Patch

```powershell
$OriginalDll = "<Steam根目录>\steamapps\workshop\content\1920960\3210888681\plugin\CatchTheMousev1.10.dll"

$PatchedDll = ".\CatchTheMousev1.10.patched.dll"

dotnet run -c Release -- `
    $OriginalDll `
    $PatchedDll
```

正常输出应类似：

```text
PATCH GET:
  System.Boolean VPet_Simulator.Core.IController::get_RePostionActive()

PATCH SET:
  System.Void VPet_Simulator.Core.IController::set_RePostionActive(System.Boolean)

Patched member references: 2

Patched DLL written successfully.
```

Patcher 只有在**恰好找到两个目标引用**时才会生成输出 DLL。

## 6. 安装修复版

先备份原 DLL，然后：

```powershell
Copy-Item `
    ".\CatchTheMousev1.10.patched.dll" `
    $OriginalDll `
    -Force
```

重新启动 VPet 并测试抓光标功能。

---

## 3. 可选：使用 ILSpy 验证

如果安装了 `ilspycmd`：

```powershell
ilspycmd .\CatchTheMousev1.10.patched.dll |
    Select-String -Pattern "RePostionActive|RePositionActive"
```

修复成功后应该只看到：

```text
RePositionActive
```

旧名称：

```text
RePostionActive
```

不应该再出现。

---

## 4. 恢复原版

如果修复版出现其他问题，完全退出 VPet 后恢复备份：

```powershell
Copy-Item `
    "CatchTheMousev1.10.dll.original.bak" `
    "CatchTheMousev1.10.dll" `
    -Force
```

也可以让 Steam Workshop 重新下载原 MOD。

---

## 5. Steam Workshop 自动覆盖

Steam Workshop 更新可能重新覆盖修改后的：

```text
CatchTheMousev1.10.dll
```

如果之后错误再次出现，请先确认 Steam 是否已经恢复了原始 DLL，然后重新应用补丁。

---

## 6. 仓库结构

```text
VPet-CatchTheCursor-Fix
│
├─ README.md
├─ README_EN.md
├─ NOTICE.md
├─ .gitignore
│
├─ prebuilt
│  └─ CatchTheMousev1.10.dll
│
├─ src
│  └─ VPetApiPatcher
│     ├─ Program.cs
│     └─ VPetApiPatcher.csproj
│
├─ scripts
├─ docs
└─ .github
   └─ workflows
```

---

## 7. 关于版权与再分发

这是一个**非官方兼容性修复项目**。

VPet、原始 CatchTheCursor MOD、Harmony、Mono.Cecil 以及其他第三方组件的权利分别属于其对应作者和项目维护者。

本仓库维护者只声明对自己编写的 Patcher、自动化脚本和项目文档拥有相应权利，不主张拥有原始 MOD 的版权。

`prebuilt/CatchTheMousev1.10.dll` 是基于原 MOD 产生的修改后二进制文件。原 Workshop 页面没有提供明确的通用二进制再分发许可证，因此建议仓库维护者取得原 MOD 作者对修改版 DLL 再分发的许可。

如果原作者发布官方兼容版本，应优先使用官方版本。

如果原作者要求移除预编译 DLL，应移除 `prebuilt/` 中的二进制文件，仅保留开源 Patcher 和修复说明。

---

## 8. Credits

感谢：

- VPet 项目及开发者
- CatchTheCursor 原 MOD 作者 `cccccchara`
- Harmony
- Mono.Cecil
- 所有反馈和测试该兼容性问题的 VPet 用户

---

[English README](./README_EN.md)
