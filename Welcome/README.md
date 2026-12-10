# Welcome

Welcome handles Discord's member-joined event. It can post a configured message to a text channel, assign one or more roles, and optionally send a direct message. Supported message placeholders are `{user}` (mention), `{username}`, `{guild}`, and `{memberCount}`. Bots are ignored by default.

## Install

Build this project with the .NET SDK and a target framework supported by your OpenBot host:

```bash
dotnet build Welcome/Welcome.csproj
```

Copy `Welcome.dll` and this directory's `extension.json` into `<OpenBot data directory>/Extensions/Welcome/`. See the [repository README](../README.md) for the copy script and manifest instructions. Restart the OpenBot process after installing or replacing the DLL.

## Configure

Settings are stored in `ExtensionConfig/Welcome/config.yml`. Map server IDs to welcome channel IDs in `Channels`, and server IDs to role ID lists in `AutoRoleIds`. `SendDirectMessage` controls DMs; `IgnoreBots` controls bot accounts.

Welcome needs the privileged `GuildMembers` gateway intent enabled in both `ModuleConfig/Discord/config.yml` and the Discord Developer Portal. Role assignment needs Manage Roles, and the bot's highest role must be above the roles it assigns. The bot also needs access to the configured welcome channels. Direct messages may fail when a member has blocked server DMs.

See the [Welcome reference](https://blocksaffinity.com/OpenBot-Documentation/official-extensions#welcome) for every setting and its default.
