#!/usr/bin/env bash
# Creates tiny 2-second placeholder videos named with TMDB ids, so the dev Jellyfin
# matches them to real metadata without needing real media. Needs ffmpeg.
set -euo pipefail
cd "$(dirname "$0")"
out=data/media/movies
mkdir -p "$out"

# "Title (Year) [tmdbid-N]" is Jellyfin's naming convention for a forced TMDB match.
titles=(
  "Iron Man (2008) [tmdbid-1726]"
  "The Incredible Hulk (2008) [tmdbid-1724]"
  "Captain America - The First Avenger (2011) [tmdbid-1771]"
  "The Avengers (2012) [tmdbid-24428]"
  "Guardians of the Galaxy (2014) [tmdbid-118340]"
  "Avengers - Infinity War (2018) [tmdbid-299536]"
  "Avengers - Endgame (2019) [tmdbid-299534]"
)

for t in "${titles[@]}"; do
  f="$out/$t/$t.mkv"
  [ -f "$f" ] && continue
  mkdir -p "$out/$t"
  ffmpeg -loglevel error -f lavfi -i color=c=black:s=320x180:d=2 -c:v libx264 -t 2 "$f"
  echo "created $t"
done
