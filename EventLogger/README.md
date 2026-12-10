# EventLogger

EventLogger is a small example extension. It listens for Discord's member-joined event and writes a log entry with the member and server names. It has no commands or configuration file.

The current example attaches two identical join handlers, so one join can produce duplicate log entries. It is intended as a starting point for learning Discord event subscriptions; use the [Welcome extension](../Welcome/README.md) for configured join messages.

## Install

Build this project with the .NET SDK and a target framework supported by your OpenBot host:

```bash
dotnet build EventLogger/EventLogger.csproj
```

Copy `EventLogger.dll` and this directory's `extension.json` into `<OpenBot data directory>/Extensions/EventLogger/`. See the [repository README](../README.md) for the copy script and manifest instructions. Restart the OpenBot process after installing or replacing the DLL.

## Discord intent

EventLogger needs the privileged `GuildMembers` gateway intent enabled in both `ModuleConfig/Discord/config.yml` and the Discord Developer Portal.
