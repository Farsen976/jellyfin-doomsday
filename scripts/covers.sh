#!/usr/bin/env bash
# Renders the playlist (square) and collection (poster) covers from docs/brand/cover.html.
# Usage: scripts/covers.sh [pack...]   (default: every pack; needs chromium and ffmpeg on PATH)
set -euo pipefail
cd "$(dirname "$0")/.."
out=src/Jellyfin.Plugin.Doomsday/Covers
tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT
packs=("$@")
[ ${#packs[@]} -gt 0 ] || packs=(mcu starwars middle-earth startrek xmen hunger-games harry-potter alien-predator the-boys dcau final-destination scream)
for pack in "${packs[@]}"; do
  # Every route the pack ships, so covers follow the pack file.
  for route in $(jq -r '.routes | keys[]' "packs/$pack.json"); do
    for shape in square:1000 poster:1500; do
      name=${shape%%:*}; h=${shape##*:}
      chromium --headless=new --hide-scrollbars --user-data-dir="$tmp/profile" --virtual-time-budget=4000 \
        --window-size=1000,"$h" --screenshot="$tmp/$pack-$route-$name.png" \
        "file://$PWD/docs/brand/cover.html?pack=$pack&route=$route&shape=$name" 2>/dev/null
      # -q:v 5 keeps each cover around 100 KB; there are six per franchise.
      ffmpeg -loglevel error -y -i "$tmp/$pack-$route-$name.png" -q:v 5 "$out/$pack-$route-$name.jpg"
      echo "wrote $out/$pack-$route-$name.jpg"
    done
  done
done
