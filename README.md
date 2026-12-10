# OpenBot Official Extensions

A collection of extensions maintained for OpenBot. Each extension is a separate .NET class library that references the OpenBot API.

## Extensions

| Project | Features |
| --- | --- |
| [Counting](Counting/README.md) | Persistent per-channel number game, configurable validation, reactions, milestones, and reset messages |
| [EventLogger](EventLogger/EventLoggerExtension.cs) | Example extension that logs Discord member join events |
| [Permissions](Permissions/PermissionsExtension.cs) | Role-based permission checks for other extensions |
| [Polls](Polls/README.md) | `/poll` command that creates reaction polls with configurable choices and channel limits |
| [ServerTools](ServerTools/README.md) | `/help`, `/ping`, `/server`, `/user`, and `/roles` commands |
| [Suggestions](Suggestions/README.md) | `/suggest` routing, length limits, per-user cooldowns, and voting reactions |
| [Welcome](Welcome/README.md) | Configurable join messages, optional direct messages, and auto-role assignment |

The [OpenBot documentation](https://blocksaffinity.com/OpenBot-Documentation/official-extensions) describes each extension's settings, behavior, and Discord permissions.

## Build and install

Build an extension with the .NET SDK and target a framework supported by the OpenBot host you plan to run. Each project contains its own `extension.json` manifest; OpenBot checks that the manifest's `apiVersion` matches the host API version.

For example, build Suggestions:

```bash
dotnet build Suggestions/Suggestions.csproj
```

Build the projects you want to install in Debug configuration, then run the copy script from this repository:

```bash
./copy-extensions.sh
```

The script looks for Debug output in the target-framework folders it supports and copies each found `<ProjectName>.dll` into `<OpenBot data directory>/Extensions/<ProjectName>/`. It does not copy `extension.json`; copy each project's manifest into the matching runtime extension folder as well. If any project has no matching DLL, the script reports it as skipped and exits with a nonzero status. The script accepts `OPENBOT_EXTENSIONS_DIR` to set a different destination directory.

Restart the OpenBot process after installing or updating assemblies. OpenBot discovers extensions on startup and synchronizes the global slash command list after they start.
