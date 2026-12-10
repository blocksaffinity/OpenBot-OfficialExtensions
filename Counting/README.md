# Counting

Counting is a persistent number sequence game. Members post the next number in a server channel. Each channel has its own saved count and last member.

A wrong number resets that channel. By default, the same member cannot post twice in a row. You can configure allowed channels, correct and incorrect reactions, milestone reactions, reset text, and whether to delete invalid messages.

## Install

Build this project with the .NET SDK and a target framework supported by your OpenBot host:

```bash
dotnet build Counting/Counting.csproj
```

Copy `Counting.dll` and this directory's `extension.json` into `<OpenBot data directory>/Extensions/Counting/`. See the [repository README](../README.md) for the copy script and its manifest behavior. Restart the OpenBot process after installing or replacing the DLL.

## Configure

Settings are stored in `ExtensionConfig/Counting/config.yml`. An empty `AllowedChannelIds` list allows counting in any server channel where the extension receives messages. Set `MilestoneInterval` to `0` to disable milestones. `ResetMessage` supports `{reason}`. Keep the `Channels` section: it stores the count and last user for each channel.

The bot needs permission to view and send messages and add reactions. Enable Manage Messages if `DeleteIncorrectMessages` is on. No additional gateway intent is required beyond OpenBot's default message intents.

See the [Counting reference](https://blocksaffinity.com/OpenBot-Documentation/official-extensions#counting) for every setting and its default.
