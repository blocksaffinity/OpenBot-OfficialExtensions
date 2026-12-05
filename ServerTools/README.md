# ServerTools

Provides help, gateway latency, server details, and member details. Commands use OpenBot's configured prefix (default `$`): `$help`, `$ping`, `$server`, `$user [@member or ID]`, and `$roles [@member or ID]`. Member lookup works for cached server members; without a target it shows the command author's profile. Server and member role details can be hidden with config options.

Build and install `ServerTools.dll` and `extension.json` in `<OpenBot data directory>/Extensions/ServerTools/`. Config is in `ExtensionConfig/ServerTools/config.yml`. Restart OpenBot after installation. The commands use the default gateway intents; server member lists come from Discord's guild cache.
