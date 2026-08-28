# VPet CatchTheCursor Fix

[中文](./README.md) | **English**

> An unofficial compatibility fix for the VPet Workshop MOD "CatchTheCursor / The pet is catching your cursor!".

This project fixes an API compatibility error that can occur when the older MOD runs on newer VPet versions:

```text
Method not found:
Boolean VPet_Simulator.Core.IController.get_RePostionActive()
```

Newer VPet versions use:

```text
RePositionActive
```

while the older MOD still references:

```text
RePostionActive
```

This repository provides two installation methods:

1. **Download and use the prebuilt patched DLL**
2. **Build the open-source patcher and patch the original Steam Workshop DLL yourself**

---

## 1. About

Original MOD:

- Name: `[Mini-Game] The pet is catching your cursor!`
- Steam Workshop Item ID: `3210888681`
- Original author: `cccccchara`
- Workshop: <https://steamcommunity.com/sharedfiles/filedetails/?id=3210888681>

Tested environment:

```text
VPet: v1.10.71 x64
Workshop Item ID: 3210888681
MOD DLL: CatchTheMousev1.10.dll
```

This project currently fixes the following API compatibility change:

```diff
- RePostionActive
+ RePositionActive
```

---

## 2. How the fix works

The original MOD contains these .NET MemberReferences:

```text
VPet_Simulator.Core.IController::get_RePostionActive()
VPet_Simulator.Core.IController::set_RePostionActive(Boolean)
```

The patcher uses `Mono.Cecil` to rewrite them as:

```text
VPet_Simulator.Core.IController::get_RePositionActive()
VPet_Simulator.Core.IController::set_RePositionActive(Boolean)
```

The patcher does not rebuild the whole decompiled MOD and does not rebuild bundled Harmony, MonoMod, Iced, or other third-party code. It only rewrites the two affected member references in the target assembly.

---

# Method 1: Use the prebuilt patched DLL

This is the easiest method.

## 1. Download the patched DLL

Download:

```text
prebuilt/CatchTheMousev1.10.dll
```
```markdown
### File verification

Current `v1.0.0` patched DLL:

```text
File: CatchTheMousev1.10.dll
SHA256: C2114F2941A2843FA5B6160484C41919D1C6BAF37FD8AF17DCCB0A442B8323B2

from this repository.

## 2. Exit VPet completely

Close VPet and make sure no VPet process remains in Task Manager.

## 3. Locate the Workshop MOD

The MOD is normally located at:

```text
<SteamRoot>\steamapps\workshop\content\1920960\3210888681\plugin\
```

The directory should contain:

```text
CatchTheMousev1.10.dll
```

Example:

```text
D:\App\Entertainment\steam\steamapps\workshop\content\1920960\3210888681\plugin\CatchTheMousev1.10.dll
```

## 4. Back up the original DLL

PowerShell:

```powershell
$WorkshopDll = "<SteamRoot>\steamapps\workshop\content\1920960\3210888681\plugin\CatchTheMousev1.10.dll"

Copy-Item `
    $WorkshopDll `
    "$WorkshopDll.original.bak" `
    -Force
```

## 5. Replace the DLL

Copy:

```text
prebuilt/CatchTheMousev1.10.dll
```

to:

```text
<SteamRoot>\steamapps\workshop\content\1920960\3210888681\plugin\
```

and overwrite the original:

```text
CatchTheMousev1.10.dll
```

## 6. Start VPet and test

Restart VPet and enable the CatchTheCursor feature.

If the following error no longer appears:

```text
IController.get_RePostionActive()
```

the compatibility fix is working.

---

# Method 2: Build and patch it yourself

Use this method if you prefer to build the patcher yourself.

## 1. Requirements

You need:

```text
.NET 9 SDK
Git
```

Check:

```powershell
dotnet --list-sdks
git --version
```

## 2. Clone the repository
```powershell
git clone https://github.com/WuChangqing1/VPet-CatchTheCursor-Fix.git
cd VPet-CatchTheCursor-Fix
```

## 3. Build the patcher

```powershell
cd .\src\VPetApiPatcher

dotnet restore
dotnet build -c Release
```

The project should build successfully with no errors.

## 4. Use the original Workshop DLL as input

Make sure the input is the original:

```text
CatchTheMousev1.10.dll
```

downloaded from Steam Workshop.

Do not use an already patched DLL as input.

## 5. Patch the DLL

```powershell
$OriginalDll = "<SteamRoot>\steamapps\workshop\content\1920960\3210888681\plugin\CatchTheMousev1.10.dll"

$PatchedDll = ".\CatchTheMousev1.10.patched.dll"

dotnet run -c Release -- `
    $OriginalDll `
    $PatchedDll
```

Expected output:

```text
PATCH GET:
  System.Boolean VPet_Simulator.Core.IController::get_RePostionActive()

PATCH SET:
  System.Void VPet_Simulator.Core.IController::set_RePostionActive(System.Boolean)

Patched member references: 2

Patched DLL written successfully.
```

The patcher writes an output DLL only when exactly two target references are found.

## 6. Install the patched DLL

Back up the original DLL first, then:

```powershell
Copy-Item `
    ".\CatchTheMousev1.10.patched.dll" `
    $OriginalDll `
    -Force
```

Restart VPet and test the feature.

---

## 3. Optional verification with ILSpy

If `ilspycmd` is installed:

```powershell
ilspycmd .\CatchTheMousev1.10.patched.dll |
    Select-String -Pattern "RePostionActive|RePositionActive"
```

A correctly patched DLL should contain:

```text
RePositionActive
```

and should no longer contain:

```text
RePostionActive
```

---

## 4. Restore the original MOD

If necessary, exit VPet completely and restore the backup:

```powershell
Copy-Item `
    "CatchTheMousev1.10.dll.original.bak" `
    "CatchTheMousev1.10.dll" `
    -Force
```

Steam Workshop can also redownload the original MOD.

---

## 5. Steam Workshop updates

Steam Workshop updates may overwrite the patched:

```text
CatchTheMousev1.10.dll
```

If the compatibility error returns after an update, check whether Steam restored the original DLL and reapply the patch if necessary.

---

## 6. Repository layout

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

## 7. Copyright and redistribution

This is an **unofficial compatibility project**.

VPet, the original CatchTheCursor MOD, Harmony, Mono.Cecil, and other third-party components remain the property of their respective authors and maintainers.

The maintainer of this repository only claims rights to the original patcher code, automation scripts, and documentation written for this compatibility project.

`prebuilt/CatchTheMousev1.10.dll` is a modified binary derived from the original MOD. The original Workshop page does not provide an explicit general binary redistribution license, so obtaining permission from the original MOD author before redistributing the modified DLL is recommended.

If the original author publishes an official compatibility update, users should prefer the official version.

If the original author requests removal of the prebuilt DLL, the binary under `prebuilt/` should be removed while the open-source patcher and documentation can remain available.

---

## 8. Credits

Thanks to:

- the VPet project and its developers
- the original CatchTheCursor MOD author `cccccchara`
- Harmony
- Mono.Cecil
- all VPet users who reported and tested this compatibility issue

---

[中文 README](./README.md)
