<script lang="ts">
  import { itemUrl, posterUrl } from './api';
  import Emblem from './Emblem.svelte';
  import { daysUntil, formatDate } from './phases';
  import type { Finale, NodeState, PathState } from './types';

  let {
    packName,
    path,
    nextUp,
    onopen,
  }: { packName: string; path: PathState; nextUp?: NodeState; onopen: (n: NodeState) => void } = $props();

  const pct = $derived(path.Progress.Total ? Math.round((path.Progress.Watched / path.Progress.Total) * 100) : 0);
  const R = 46;
  const C = 2 * Math.PI * R;
  const finale = $derived<Finale | undefined>(path.Finale);
  const days = $derived(finale ? daysUntil(finale.ReleaseDate) : 0);
  const remaining = $derived(path.Progress.Owned - path.Progress.Watched);

  function nextLine(n: NodeState): string {
    if (n.Status === 'inProgress' && n.Episodes) return `${n.Episodes.Watched} of ${n.Episodes.Owned} episodes watched`;
    if (n.Status === 'inProgress') return 'Pick up where you left off';
    return `${n.Year}${n.Group ? ' · ' + n.Group : ''}`;
  }
</script>

<section class="hero">
  <div class="intro">
    <p class="eyebrow">{packName}</p>
    <h1>{path.Route.Name}</h1>
    {#if path.Route.Description}<p class="desc">{path.Route.Description}</p>{/if}

    <div class="stats">
      <div class="ring" role="img" aria-label="{pct}% watched">
        <svg viewBox="0 0 110 110" width="110" height="110">
          <circle cx="55" cy="55" r={R} class="track" />
          <circle cx="55" cy="55" r={R} class="fill" stroke-dasharray="{(C * pct) / 100} {C}" transform="rotate(-90 55 55)" />
        </svg>
        <span class="pct">{pct}<small>%</small></span>
      </div>
      <dl>
        <div><dt>Watched</dt><dd>{path.Progress.Watched}<span>/ {path.Progress.Total}</span></dd></div>
        <div><dt>In library</dt><dd>{path.Progress.Owned}</dd></div>
        <div><dt>Ready to watch</dt><dd>{remaining}</dd></div>
      </dl>
    </div>
  </div>

  {#if finale}
    <aside class="countdown" aria-label="{days} days until {finale.Title}">
      <div class="emblem"><Emblem size={92} /></div>
      <div>
        <p class="eyebrow">The finale</p>
        <p class="days">{days}<span>{days === 1 ? 'day' : 'days'}</span></p>
        <p class="until">until <strong>{finale.Title}</strong> · {formatDate(finale.ReleaseDate)}</p>
      </div>
    </aside>
  {/if}

  {#if nextUp}
    <article class="next">
      <button class="poster" onclick={() => onopen(nextUp)} aria-label="Details for {nextUp.Title}">
        {#if nextUp.ItemId}<img src={posterUrl(nextUp.ItemId, 240)} alt="" />{/if}
      </button>
      <div class="next-body">
        <p class="eyebrow">{nextUp.Status === 'inProgress' ? 'Continue' : 'Up next'}</p>
        <h2>{nextUp.Title}</h2>
        <p class="meta">{nextLine(nextUp)}</p>
        {#if nextUp.Episodes && nextUp.Episodes.Owned > 0}
          <div class="bar"><span style="width: {(nextUp.Episodes.Watched / nextUp.Episodes.Owned) * 100}%"></span></div>
        {/if}
        <div class="actions">
          {#if nextUp.ItemId}
            <a class="btn primary" href={itemUrl(nextUp.ItemId)} target="_top">
              <svg viewBox="0 0 16 16" width="14" height="14" aria-hidden="true"><path d="M4 2.5v11l9-5.5z" fill="currentColor" /></svg>
              Watch in Jellyfin
            </a>
          {/if}
          <button class="btn" onclick={() => onopen(nextUp)}>Details</button>
        </div>
      </div>
    </article>
  {:else if path.Progress.Owned > 0}
    <article class="next done">
      <div class="next-body">
        <p class="eyebrow">All caught up</p>
        <h2>You’ve watched everything you own on this route.</h2>
      </div>
    </article>
  {/if}
</section>

<style>
  .hero {
    display: grid;
    grid-template-columns: minmax(0, 1.25fr) minmax(0, 1fr);
    grid-template-areas:
      'intro countdown'
      'next next';
    gap: 20px;
    align-items: stretch;
  }
  .intro {
    grid-area: intro;
    display: grid;
    gap: 6px;
    align-content: start;
    min-width: 0;
  }
  h1 {
    margin: 0;
    font-family: var(--display);
    font-weight: 800;
    font-size: clamp(48px, 9vw, 104px);
    line-height: 0.88;
    letter-spacing: 0.005em;
    text-transform: uppercase;
    text-wrap: balance;
    background: linear-gradient(180deg, #ffffff 30%, #9fc9b8);
    -webkit-background-clip: text;
    background-clip: text;
    color: transparent;
  }
  .desc {
    margin: 4px 0 0;
    color: var(--muted);
    max-width: 52ch;
  }
  .stats {
    display: flex;
    align-items: center;
    gap: 22px;
    margin-top: 14px;
    flex-wrap: wrap;
  }
  .ring {
    position: relative;
    width: 110px;
    height: 110px;
    flex: none;
  }
  .ring .track {
    fill: none;
    stroke: rgba(255, 255, 255, 0.07);
    stroke-width: 10;
  }
  .ring .fill {
    fill: none;
    stroke: var(--green);
    stroke-width: 10;
    stroke-linecap: round;
    filter: drop-shadow(0 0 6px var(--glow));
    transition: stroke-dasharray 0.6s ease;
  }
  .pct {
    position: absolute;
    inset: 0;
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 1px;
    font-family: var(--display);
    font-weight: 800;
    font-size: 34px;
  }
  .pct small {
    font-size: 16px;
    color: var(--muted);
  }
  dl {
    display: flex;
    gap: 22px;
    margin: 0;
    flex-wrap: wrap;
  }
  dt {
    font-size: 11px;
    font-weight: 650;
    letter-spacing: 0.12em;
    text-transform: uppercase;
    color: var(--muted);
  }
  dd {
    margin: 0;
    font-family: var(--display);
    font-weight: 800;
    font-size: 36px;
    line-height: 1;
    font-variant-numeric: tabular-nums;
  }
  dd span {
    font-size: 18px;
    color: var(--dim);
    margin-left: 4px;
  }
  .countdown {
    grid-area: countdown;
    display: flex;
    align-items: center;
    gap: 18px;
    padding: 22px 24px;
    border-radius: var(--radius);
    background:
      radial-gradient(120% 140% at 0% 0%, rgba(66, 227, 155, 0.18), transparent 55%),
      linear-gradient(160deg, #10201b, #0b1315);
    border: 1px solid rgba(66, 227, 155, 0.25);
    min-width: 0;
  }
  .emblem {
    flex: none;
  }
  .days {
    margin: 0;
    font-family: var(--display);
    font-weight: 800;
    font-size: clamp(56px, 7vw, 84px);
    line-height: 0.9;
    color: var(--green);
    text-shadow: 0 0 28px var(--glow);
    font-variant-numeric: tabular-nums;
  }
  .days span {
    font-size: 0.36em;
    margin-left: 8px;
    color: var(--fg);
    text-shadow: none;
    text-transform: uppercase;
    letter-spacing: 0.08em;
  }
  .until {
    margin: 6px 0 0;
    color: var(--muted);
    font-size: 14px;
  }
  .until strong {
    color: var(--fg);
  }
  .next {
    grid-area: next;
    display: flex;
    gap: 20px;
    align-items: center;
    padding: 16px;
    border-radius: var(--radius);
    background: var(--panel);
    border: 1px solid var(--line);
    backdrop-filter: blur(10px);
    min-width: 0;
  }
  .poster {
    flex: none;
    width: 92px;
    aspect-ratio: 2 / 3;
    padding: 0;
    border: 0;
    border-radius: 12px;
    overflow: hidden;
    background: var(--night-2);
    cursor: pointer;
    box-shadow: 0 12px 30px -10px rgba(0, 0, 0, 0.8), 0 0 0 2px rgba(66, 227, 155, 0.5);
  }
  .poster img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }
  .next-body {
    display: grid;
    gap: 4px;
    min-width: 0;
  }
  h2 {
    margin: 0;
    font-family: var(--display);
    font-weight: 800;
    font-size: clamp(26px, 3.4vw, 36px);
    line-height: 1;
    text-transform: uppercase;
  }
  .done h2 {
    font-size: 24px;
    text-transform: none;
  }
  .meta {
    margin: 0;
    color: var(--muted);
    font-size: 14px;
  }
  .bar {
    height: 6px;
    max-width: 280px;
    border-radius: 99px;
    background: rgba(255, 255, 255, 0.08);
    overflow: hidden;
    margin-top: 4px;
  }
  .bar span {
    display: block;
    height: 100%;
    background: var(--amber);
  }
  .actions {
    display: flex;
    gap: 10px;
    flex-wrap: wrap;
    margin-top: 10px;
  }
  @media (max-width: 760px) {
    .hero {
      grid-template-columns: minmax(0, 1fr);
      grid-template-areas: 'intro' 'countdown' 'next';
    }
    .ring {
      width: 88px;
      height: 88px;
    }
    .ring svg {
      width: 88px;
      height: 88px;
    }
    .pct {
      font-size: 28px;
    }
    dd {
      font-size: 30px;
    }
    .countdown {
      padding: 16px 18px;
    }
    .emblem :global(svg) {
      width: 64px;
      height: 64px;
    }
  }
</style>
