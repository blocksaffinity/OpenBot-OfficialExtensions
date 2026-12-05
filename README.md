# OpenBot-OfficialExtensions
Officially developed and maintained extensions for OpenBot.

## Extensions

| Project | What it does |
| --- | --- |
| [Counting](Counting/README.md) | Persistent per-channel counting game |
| [Welcome](Welcome/README.md) | Configurable join messages per server |
| [Suggestions](Suggestions/README.md) | Routes member suggestions to a review channel |
| [Polls](Polls/README.md) | Creates reaction polls with numbered options |
| [ServerTools](ServerTools/README.md) | Help, latency, server and member information commands |

Each directory is an independent .NET class library. Projects target .NET 10 and reference this checkout's `OpenBot.API`. Each includes an `extension.json` manifest and a starter `config.yml`; see its README for build, install, intent, and permission requirements. Update the manifest's exact `apiVersion` when compiling against a different OpenBot API version.

After building the extensions, run `./copy-extensions.sh` to copy each project's matching DLL into the local OpenBot runtime extensions directory. The script accepts `OPENBOT_EXTENSIONS_DIR` to override that destination and only copies `<project>/<project>.dll`, not dependency DLLs.
