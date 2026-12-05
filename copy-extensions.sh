#!/usr/bin/env bash

set -uo pipefail

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
extensions_dir="${OPENBOT_EXTENSIONS_DIR:-$HOME/.local/share/blocksaffinity/OpenBot/Extensions}"
failed=0
copied=0

for project_file in "$script_dir"/*/*.csproj; do
    [[ -f "$project_file" ]] || continue

    extension_name="$(basename -- "$(dirname -- "$project_file")")"
    source_dll=""

    # Prefer net10.0 when both target-framework outputs exist.
    for target_framework in net10.0 net11.0; do
        candidate="$script_dir/$extension_name/bin/Debug/$target_framework/$extension_name.dll"
        if [[ -f "$candidate" ]]; then
            source_dll="$candidate"
            break
        fi
    done

    if [[ -z "$source_dll" ]]; then
        printf 'Skipped %s: expected %s.dll under bin/Debug/net10.0 or net11.0; build the project first.\n' \
            "$extension_name" "$extension_name" >&2
        failed=1
        continue
    fi

    destination_dir="$extensions_dir/$extension_name"
    if ! mkdir -p -- "$destination_dir" || ! cp -- "$source_dll" "$destination_dir/$extension_name.dll"; then
        printf 'Failed to copy %s.\n' "$extension_name" >&2
        failed=1
        continue
    fi

    printf 'Copied %s -> %s/%s.dll\n' "$source_dll" "$destination_dir" "$extension_name"
    copied=$((copied + 1))
done

printf 'Copied %d extension DLL(s).\n' "$copied"
exit "$failed"
