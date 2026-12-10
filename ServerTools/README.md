# ServerTools

Provides slash commands for help, gateway latency, server details, member details, and member roles: `/help`, `/ping`, `/server`, `/user [member]`, and `/roles [member]`. Member lookup uses the server's cached member list; without a target it shows the invoking member. Server and member role details can be hidden with config options.

Build and install `ServerTools.dll` and `extension.json` in `<OpenBot data directory>/Extensions/ServerTools/`. Config is in `ExtensionConfig/ServerTools/config.yml`. Restart OpenBot after installation. Slash commands are synchronized globally at bot startup and may take time to appear in Discord. The commands use the default gateway intents; server member details come from Discord's guild cache.
