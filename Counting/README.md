# Counting

A persistent count-up game, tracked independently in each server channel. Members post `1`, `2`, `3`, and so on. A wrong number resets that channel; when enabled, a person cannot post two numbers in a row. Correct/incorrect counts can receive configurable reactions, milestones can get a celebration reaction, and invalid messages can optionally be deleted. State is saved in the extension's YAML configuration after each count or reset.

## Setup

Build this project, then copy `bin/Release/net10.0/Counting.dll` and `extension.json` into `<OpenBot data directory>/Extensions/Counting/`. OpenBot must be built against API `0.2.0-beta`. Restart the bot after installation. No extra gateway intents are needed beyond the default `GuildMessages` and `MessageContent` intents.

Settings are in `ExtensionConfig/Counting/config.yml`. An empty `AllowedChannelIds` list enables counting in every server channel; otherwise, list channel IDs. `MilestoneInterval: 0` disables milestone reactions. `ResetMessage` supports `{reason}`. Reactions require Add Reactions permission; deleting incorrect messages requires Manage Messages. `Channels` stores runtime state and should be retained between runs.
