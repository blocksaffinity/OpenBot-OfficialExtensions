# ServerTools

ServerTools adds Discord slash commands for `/help`, `/ping`, `/server`, `/user [member]`, and `/roles [member]`. They show available commands, gateway latency, server details, and member account or role details. If no member is selected, `/user` and `/roles` use the person who ran the command.

Member details come from OpenBot's cached server member list. A member who is not currently in that cache cannot be looked up. Configuration can hide the role list and the server's channel and role totals.

## Install

Build this project with the .NET SDK and a target framework supported by your OpenBot host:

```bash
dotnet build ServerTools/ServerTools.csproj
```

Copy `ServerTools.dll` and this directory's `extension.json` into `<OpenBot data directory>/Extensions/ServerTools/`. See the [repository README](../README.md) for the copy script and manifest instructions. Restart the OpenBot process after installing or replacing the DLL. Global slash commands may take time to appear in Discord.

## Configure

Settings are stored in `ExtensionConfig/ServerTools/config.yml`. You can disable the extension, change each command name, hide `/roles`, or hide channel and role totals in `/server`. With `ShowMemberRoles` disabled, `/roles` is not registered and `/user` omits roles.

See the [ServerTools reference](https://blocksaffinity.com/OpenBot-Documentation/official-extensions#servertools) for every setting and its default.
