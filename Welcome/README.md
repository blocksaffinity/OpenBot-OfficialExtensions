# Welcome

Posts a configurable message when someone joins a server. Configure one destination text channel ID per guild in `ExtensionConfig/Welcome/config.yml`. It can also assign configured auto-roles and send a direct-message welcome. Message placeholders: `{user}` (mention), `{username}`, `{guild}`, and `{memberCount}`.

Build and install `Welcome.dll` plus `extension.json` in `<OpenBot data directory>/Extensions/Welcome/`. Restart OpenBot after installation or config edits. This extension needs Discord's `GuildMembers` gateway intent enabled both in `ModuleConfig/Discord/config.yml` and in the bot's Discord Developer Portal settings. The host's default intents do not include this privileged intent. Auto-role assignment also requires Manage Roles and the bot's highest role to be above each configured role. Ensure it can view and send messages in configured channels. DMs are optional and can fail when a member blocks server DMs.
