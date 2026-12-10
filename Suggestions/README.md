# Suggestions

Suggestions adds a `/suggest` slash command. A member submits an idea from a server; the extension posts it in that server's configured review channel. It can enforce a text length range and per-user cooldown, add 👍/👎 reactions, show or hide the submitter, and send a private confirmation. Submitted text is sent without parsing mentions.

## Install

Build this project with the .NET SDK and a target framework supported by your OpenBot host:

```bash
dotnet build Suggestions/Suggestions.csproj
```

Copy `Suggestions.dll` and this directory's `extension.json` into `<OpenBot data directory>/Extensions/Suggestions/`. See the [repository README](../README.md) for the copy script and manifest instructions. Restart the OpenBot process after installing or replacing the DLL. Global slash commands may take time to appear in Discord.

## Configure

Settings are stored in `ExtensionConfig/Suggestions/config.yml`. Set `Channels` to map each server ID to its suggestions channel ID. A server without a mapping cannot accept suggestions. Set the cooldown to `0` to disable it. The bot needs view/send permission in the review channel and Add Reactions if voting reactions are enabled.

See the [Suggestions reference](https://blocksaffinity.com/OpenBot-Documentation/official-extensions#suggestions) for every setting and its default.
