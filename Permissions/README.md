# Permissions

Permissions is a service extension that lets other extensions register permission names and check whether a server member has one through any of their Discord roles. It does not add a user command.

## Install

Build this project with the .NET SDK and a target framework supported by your OpenBot host:

```bash
dotnet build Permissions/Permissions.csproj
```

Copy `Permissions.dll` and this directory's `extension.json` into `<OpenBot data directory>/Extensions/Permissions/`. See the [repository README](../README.md) for the copy script and manifest instructions. Restart the OpenBot process after installing or replacing the DLL.

## Configure role grants

Edit `ExtensionConfig/Permissions/config.yml`. Each key under `Permissions` is a Discord role ID; its list contains permissions granted to that role:

```yaml
Permissions:
  123456789012345678:
    - extension.Counting.Reset
```

Permission names must follow `extension.<ExtensionName>.<PermissionName>`. Use PascalCase segments and specific permission names; the current validator does not accept `*`. Names are checked without regard to letter case. Restart OpenBot after editing the config so the extension loads the new role grants.

An extension developer must reference this project to use `RegisterPermission` or `HasPermission`. See the [role permission walkthrough](https://blocksaffinity.com/OpenBot-Documentation/essentials/extension#use-the-permissions-extension) and [Permissions reference](https://blocksaffinity.com/OpenBot-Documentation/official-extensions#permissions).
