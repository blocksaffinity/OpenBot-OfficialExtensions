# Suggestions

Members submit ideas with `/suggest`. The extension forwards the text to one configured suggestions channel per guild and can add 👍/👎 reactions for community feedback. Configurable length limits, per-user cooldown, submitter visibility, and confirmation text help server admins tune submissions. User text is posted without allowing mention parsing.

Build and install `Suggestions.dll` and `extension.json` in `<OpenBot data directory>/Extensions/Suggestions/`. Set a mapping from each guild ID to its destination channel ID in `ExtensionConfig/Suggestions/config.yml`, then restart OpenBot. Slash commands are synchronized globally at bot startup and may take time to appear in Discord. Give the bot view/send/reaction permissions in the destination channel.
