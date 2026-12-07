# Contributing

Thanks for helping. Small, focused PRs are easiest to review.

- **Fix a debut or add a title:** edit [`packs/mcu.json`](packs/mcu.json) (TMDB ids plus `imdb`, and `tvdb` for shows, so libraries identified without TMDB still match; `introduces` for character debuts), then run `dotnet test`. Most contributions are this.
- **New franchise:** add a pack next to `mcu.json` following [`packs/schema.json`](packs/schema.json). Covers for its playlists and collections are optional: add a route to [`docs/brand/cover.html`](docs/brand/cover.html) and run `scripts/covers.sh`, which writes `src/Jellyfin.Plugin.Doomsday/Covers/{pack}-{route}-{square|poster}.jpg`. Keep them original: no studio artwork.
- **Code:** set up with the *Develop* steps in the [README](README.md), check your change on `dev/up.sh`, and make sure `npm run check` (in `web/`) and `dotnet test` pass.
- **Commits:** [conventional commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`…).
- **Bugs and ideas:** open an issue with your Jellyfin version and what you saw.
