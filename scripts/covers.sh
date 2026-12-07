#!/usr/bin/env bash
# Renders the playlist (square) and collection (poster) covers from docs/brand/cover.html.
# Usage: scripts/covers.sh   (needs chromium and ffmpeg on PATH)
set -euo pipefail
cd "$(dirname "$0")/.."
out=src/Jellyfin.Plugin.Doomsday/Covers
tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT
for route in release chronological essentials; do
  for shape in square:1000 poster:1500; do
    name=${shape%%:*}; h=${shape##*:}
    chromium --headless=new --hide-scrollbars --user-data-dir="$tmp/profile" --virtual-time-budget=4000 \
      --window-size=1000,"$h" --screenshot="$tmp/$route-$name.png" \
      "file://$PWD/docs/brand/cover.html?route=$route&shape=$name" 2>/dev/null
    ffmpeg -loglevel error -y -i "$tmp/$route-$name.png" -q:v 3 "$out/mcu-$route-$name.jpg"
    echo "wrote $out/mcu-$route-$name.jpg"
  done
done
