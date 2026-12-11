# Contributing

Thanks for helping. Small, focused PRs are easiest to review.

- **Fix a debut or add a title:** edit the franchise's pack in [`packs/`](packs/) (TMDB ids plus `imdb`, and `tvdb` for shows, so libraries identified without TMDB still match; `introduces` for character debuts), then run `dotnet test`. Most contributions are this.
- **New franchise:** it's one file, `packs/<id>.json`, following [`packs/schema.json`](packs/schema.json) (copy a pack like [`final-destination.json`](packs/final-destination.json) to start).
  - Give every node its TMDB id, plus `imdb` and (for shows) `tvdb`. Split a show into season nodes only where the order needs it.
  - Routes: `release` and `chronological`, plus a third only when it's an order fans actually use (like Star Wars' Machete order). Give that one a short `tagline` for its covers.
  - `theme.accent` is the franchise's colour. For `theme.emblem`, find an icon on [game-icons.net](https://game-icons.net) and run `scripts/emblem.sh <artist>/<icon>` (e.g. `lorc/skull-crack`), which adds the SVG and credits it; leave `emblem` out to use Doomsday's mask. No studio logos, and two franchises can't share one.
  - `category` is its shelf in the picker (`superheroes`, `sci-fi`, `fantasy`, `horror` or `other`), and `popularity` (1 to 100) places it on that shelf.
  - Run `dotnet test`, then check it on `dev/up.sh`. Covers are drawn from the pack in CI; to preview them, run `scripts/covers.sh <id>`.
- **Code:** set up with the *Develop* steps in the [README](README.md), check your change on `dev/up.sh`, and make sure `npm run check` (in `web/`) and `dotnet test` pass.
- **Commits:** [conventional commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`…).
- **Bugs and ideas:** open an issue with your Jellyfin version and what you saw.
