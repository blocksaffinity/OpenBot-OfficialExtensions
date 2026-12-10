# Polls

Create a reaction poll with `/poll`. The slash command asks for a question and between two and ten choices; each choice receives a numbered reaction. The poll is posted as an embed. Config can restrict poll commands to selected channels and hide the creator.

Build and install `Polls.dll` and `extension.json` in `<OpenBot data directory>/Extensions/Polls/`. Settings are in `ExtensionConfig/Polls/config.yml`. An empty `AllowedChannelIds` list allows polls in any server channel. Restart OpenBot after installation/config edits. Slash commands are synchronized globally at bot startup and may take time to appear in Discord. The bot needs view/send/embed/reaction permissions in the channel.
