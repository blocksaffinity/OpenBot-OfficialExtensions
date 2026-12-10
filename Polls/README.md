# Polls

Polls adds a `/poll` slash command. It creates an embed with a question and between two and ten choices, then adds a numbered reaction to vote for each choice. The extension can limit where polls are created and hide the creator's name.

## Install

Build the project with the .NET SDK and a target framework supported by your OpenBot host:

```bash
dotnet build Polls/Polls.csproj
```

Copy `Polls.dll` and this directory's `extension.json` into `<OpenBot data directory>/Extensions/Polls/`. See the [repository README](../README.md) for the copy script and manifest instructions. Restart the OpenBot process after installing or replacing the DLL. Global slash commands may take time to appear in Discord.

## Configure

Settings are stored in `ExtensionConfig/Polls/config.yml`. `AllowedChannelIds` restricts the command to selected channel IDs; an empty list means no channel ID restriction. `MinimumOptions` and `MaximumOptions` control how many choices the command accepts. The question limit is 256 characters and each choice can be up to 100 characters.

The bot needs to view and send messages, embed links, and add reactions in the channel. Config changes are loaded when the extension starts, so restart OpenBot after editing the file.

See the [Polls reference](https://blocksaffinity.com/OpenBot-Documentation/official-extensions#polls) for every setting and its default.
