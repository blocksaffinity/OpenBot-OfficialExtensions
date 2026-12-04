# Welcome

Posts a configurable message when someone joins a server. Configure one destination text channel ID per guild in `ExtensionConfig/Welcome/config.yml`. Message placeholders: `{user}` (mention), `{username}`, `{guild}`, and `{memberCount}`.

Build and install `Welcome.dll` plus `extension.json` in `<OpenBot data directory>/Extensions/Welcome/`. Restart OpenBot after installation or config edits. This extension needs Discord's `GuildMembers` gateway intent enabled both in `ModuleConfig/Discord/config.yml` and in the bot's Discord Developer Portal settings. The host's default intents do not include this privileged intent. Ensure the bot can view and send messages in each configured channel.
