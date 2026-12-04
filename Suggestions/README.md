# Suggestions

Members submit ideas with the configured-prefix command (default: `$suggest your idea`). The extension forwards the text to one configured suggestions channel per guild and can add 👍/👎 reactions for community feedback. User text is posted without allowing mention parsing.

Build and install `Suggestions.dll` and `extension.json` in `<OpenBot data directory>/Extensions/Suggestions/`. Set channel IDs in `ExtensionConfig/Suggestions/config.yml`, then restart OpenBot. Uses default `GuildMessages` and `MessageContent` intents. Give the bot view/send/reaction permissions in the destination channel.
