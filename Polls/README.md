# Polls

Create a reaction poll with the configured OpenBot prefix (default: `$poll Is this useful? | Yes | No`). Each option receives a numbered reaction. The poll is posted as an embed; question and option sizes are checked against Discord limits. Config can restrict poll commands to selected channels, hide the creator, and delete the source command after a poll is created.

Build and install `Polls.dll` and `extension.json` in `<OpenBot data directory>/Extensions/Polls/`. Settings are in `ExtensionConfig/Polls/config.yml`. An empty `AllowedChannelIds` list allows polls in any server channel. Deleting the source command requires Manage Messages. Restart OpenBot after installation/config edits. Uses the default `GuildMessages` and `MessageContent` intents. The bot needs view/send/embed/reaction permissions in the channel.
