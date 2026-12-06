<script lang="ts">
  import { posterUrl } from './api';
  import type { Finale, NodeState } from './types';

  let {
    nodes,
    nextUpKey,
    finale,
    selectedKey,
    onselect,
  }: {
    nodes: NodeState[];
    nextUpKey?: string;
    finale?: Finale;
    selectedKey?: string | null;
    onselect: (n: NodeState) => void;
  } = $props();

  const R = 34;
  const ROW = 128;
  const BANNER = 64;
  const TOP = 36;

  let width = $state(720);

  interface Placed {
    node: NodeState;
    x: number;
    y: number;
    labelLeft: boolean;
  }

  const layout = $derived.by(() => {
    const w = Math.max(320, Math.min(width, 760));
    const cx = w / 2;
    const amp = Math.min(w * 0.3, 210);
    const placed: Placed[] = [];
    const banners: { label: string; y: number }[] = [];
    let y = TOP;
    let prev: string | undefined;
    nodes.forEach((node, i) => {
      if (node.Group && node.Group !== prev) {
        banners.push({ label: node.Group, y: y + 18 });
        y += BANNER;
      }
      prev = node.Group;
      const x = cx + amp * Math.sin(i * 0.85);
      placed.push({ node, x, y: y + R, labelLeft: x > cx });
      y += ROW;
    });
    const fin = finale ? { x: cx, y: y + 30 } : null;
    const points = placed.map((p) => [p.x, p.y] as [number, number]);
    if (fin) points.push([fin.x, fin.y]);
    let lastWatched = -1;
    placed.forEach((p, i) => p.node.Status === 'watched' && (lastWatched = i));
    return {
      w,
      h: (fin ? fin.y + 150 : y + 40),
      placed,
      banners,
      fin,
      track: smooth(points),
      lit: lastWatched > 0 ? smooth(points.slice(0, lastWatched + 1)) : '',
    };
  });

  // Catmull-Rom spline through the node centers, as cubic Béziers.
  function smooth(pts: [number, number][]): string {
    if (pts.length < 2) return '';
    let d = `M${pts[0][0]},${pts[0][1]}`;
    for (let i = 0; i < pts.length - 1; i++) {
      const p0 = pts[Math.max(0, i - 1)];
      const p1 = pts[i];
      const p2 = pts[i + 1];
      const p3 = pts[Math.min(pts.length - 1, i + 2)];
      const c1 = [p1[0] + (p2[0] - p0[0]) / 6, p1[1] + (p2[1] - p0[1]) / 6];
      const c2 = [p2[0] - (p3[0] - p1[0]) / 6, p2[1] - (p3[1] - p1[1]) / 6];
      d += ` C${c1[0]},${c1[1]} ${c2[0]},${c2[1]} ${p2[0]},${p2[1]}`;
    }
    return d;
  }

  function wrap(title: string, max = 20): string[] {
    const words = title.split(' ');
    const lines: string[] = [];
    let line = '';
    for (const w of words) {
      if ((line + ' ' + w).trim().length > max && line) {
        lines.push(line);
        line = w;
      } else line = (line + ' ' + w).trim();
    }
    if (line) lines.push(line);
    if (lines.length > 2) return [lines[0], lines.slice(1).join(' ').slice(0, max - 1) + '…'];
    return lines;
  }

  const CIRC = 2 * Math.PI * (R + 5);
  function progressDash(n: NodeState): string {
    const frac = n.Episodes && n.Episodes.Owned > 0 ? n.Episodes.Watched / n.Episodes.Owned : 0.5;
    return `${CIRC * Math.max(0.08, frac)} ${CIRC}`;
  }

  const statusText: Record<NodeState['Status'], string> = {
    watched: 'watched',
    inProgress: 'in progress',
    owned: 'ready to watch',
    missing: 'not in library',
  };

  function daysUntil(date: string): number {
    const ms = new Date(date + 'T00:00:00').getTime() - Date.now();
    return Math.max(0, Math.ceil(ms / 86_400_000));
  }

  function key(e: KeyboardEvent, n: NodeState) {
    if (e.key === 'Enter' || e.key === ' ') {
      e.preventDefault();
      onselect(n);
    }
  }
</script>

<div class="map" bind:clientWidth={width}>
  <svg viewBox="0 0 {layout.w} {layout.h}" width={layout.w} height={layout.h} role="group" aria-label="Watch path">
    <defs>
      <clipPath id="poster-clip" clipPathUnits="objectBoundingBox">
        <circle cx="0.5" cy="0.5" r="0.5" />
      </clipPath>
      <filter id="glow" x="-50%" y="-50%" width="200%" height="200%">
        <feGaussianBlur stdDeviation="6" result="b" />
        <feMerge><feMergeNode in="b" /><feMergeNode in="SourceGraphic" /></feMerge>
      </filter>
    </defs>

    <path class="track" d={layout.track} />
    {#if layout.lit}<path class="track lit" d={layout.lit} />{/if}

    {#each layout.banners as b (b.label + b.y)}
      <g class="banner" transform="translate({layout.w / 2},{b.y})">
        <rect x="-70" y="-15" width="140" height="30" rx="15" />
        <text text-anchor="middle" y="5">{b.label}</text>
      </g>
    {/each}

    {#each layout.placed as p (p.node.Key)}
      {@const n = p.node}
      <g
        class="node {n.Status}"
        class:next={n.Key === nextUpKey}
        class:selected={n.Key === selectedKey}
        transform="translate({p.x},{p.y})"
        role="button"
        tabindex="0"
        aria-label="{n.Title} ({n.Year}), {statusText[n.Status]}"
        onclick={() => onselect(n)}
        onkeydown={(e) => key(e, n)}
      >
        {#if n.Key === nextUpKey}<circle class="pulse" r={R + 12} />{/if}
        <circle class="base" r={R} />
        {#if n.ItemId && n.Status !== 'missing'}
          <image
            href={posterUrl(n.ItemId)}
            x={-R}
            y={-R}
            width={R * 2}
            height={R * 2}
            preserveAspectRatio="xMidYMid slice"
            clip-path="url(#poster-clip)"
          />
        {:else}
          <path class="lock" d="M-7,-2 v-5 a7,7 0 0 1 14,0 v5 M-10,-2 h20 v14 h-20 z" />
        {/if}
        <circle class="ring" r={R + 5} />
        {#if n.Status === 'inProgress'}
          <circle class="arc" r={R + 5} stroke-dasharray={progressDash(n)} transform="rotate(-90)" />
        {/if}
        {#if n.Status === 'watched'}
          <g class="check" transform="translate({R * 0.72},{-R * 0.72})">
            <circle r="11" />
            <path d="M-5,0 l3.5,3.5 l6,-7" />
          </g>
        {/if}
        <g class="label" transform="translate({p.labelLeft ? -(R + 16) : R + 16},-6)">
          {#each wrap(n.Title) as line, li (li)}
            <text text-anchor={p.labelLeft ? 'end' : 'start'} y={li * 17}>{line}</text>
          {/each}
          <text class="meta" text-anchor={p.labelLeft ? 'end' : 'start'} y={wrap(n.Title).length * 17 + 2}>
            {n.Year}{n.Type === 'tv' ? ' · series' : ''}{n.Key === nextUpKey ? ' · up next' : ''}
          </text>
        </g>
      </g>
    {/each}

    {#if finale && layout.fin}
      <g class="finale" transform="translate({layout.fin.x},{layout.fin.y})" role="img" aria-label="{finale.Title}, {daysUntil(finale.ReleaseDate)} days away">
        <rect x="-46" y="-46" width="92" height="92" rx="18" transform="rotate(45)" filter="url(#glow)" />
        <text class="days" text-anchor="middle" y="4">{daysUntil(finale.ReleaseDate)}</text>
        <text class="unit" text-anchor="middle" y="22">days</text>
        <text class="title" text-anchor="middle" y="96">{finale.Title}</text>
        <text class="meta" text-anchor="middle" y="116">
          {new Date(finale.ReleaseDate + 'T00:00:00').toLocaleDateString(undefined, { month: 'short', day: 'numeric', year: 'numeric' })}
        </text>
      </g>
    {/if}
  </svg>
</div>

<style>
  .map {
    width: 100%;
    display: flex;
    justify-content: center;
    overflow: hidden;
  }
  svg {
    max-width: 100%;
    height: auto;
    overflow: visible;
  }
  .track {
    fill: none;
    stroke: var(--line);
    stroke-width: 10;
    stroke-linecap: round;
    stroke-dasharray: 2 16;
  }
  .track.lit {
    stroke: var(--green);
    stroke-dasharray: none;
    stroke-width: 6;
    opacity: 0.85;
  }
  .banner rect {
    fill: var(--bg-2);
    stroke: var(--line);
  }
  .banner text {
    fill: var(--muted);
    font: 600 12px var(--body);
    letter-spacing: 0.12em;
    text-transform: uppercase;
  }
  .node {
    cursor: pointer;
    outline: none;
  }
  .node .base {
    fill: var(--panel);
  }
  .node .ring {
    fill: none;
    stroke: var(--muted);
    stroke-width: 3;
  }
  .node.missing .base {
    fill: var(--bg-2);
  }
  .node.missing .ring {
    stroke: var(--dim);
    stroke-dasharray: 4 5;
  }
  .node .lock {
    fill: none;
    stroke: var(--dim);
    stroke-width: 2.5;
    stroke-linejoin: round;
  }
  .node.owned image {
    opacity: 0.9;
  }
  .node.watched .ring {
    stroke: var(--green);
    stroke-width: 4;
  }
  .node.inProgress .ring {
    stroke: var(--line);
  }
  .node .arc {
    fill: none;
    stroke: var(--amber);
    stroke-width: 4;
    stroke-linecap: round;
  }
  .check circle {
    fill: var(--green);
  }
  .check path {
    fill: none;
    stroke: #06120c;
    stroke-width: 2.6;
    stroke-linecap: round;
    stroke-linejoin: round;
  }
  .pulse {
    fill: var(--green-glow);
    transform-origin: center;
    animation: pulse 2s ease-out infinite;
  }
  @keyframes pulse {
    from {
      transform: scale(0.8);
      opacity: 0.9;
    }
    to {
      transform: scale(1.25);
      opacity: 0;
    }
  }
  .node:focus-visible .ring,
  .node.selected .ring {
    stroke: var(--fg);
    stroke-width: 4;
  }
  .label text {
    fill: var(--fg);
    font: 600 14px var(--body);
  }
  .node.missing .label text {
    fill: var(--muted);
  }
  .label .meta,
  .finale .meta {
    fill: var(--muted);
    font: 500 12px var(--body);
  }
  .finale rect {
    fill: #10251c;
    stroke: var(--green);
    stroke-width: 3;
  }
  .finale .days {
    fill: var(--green);
    font: 700 30px var(--display);
  }
  .finale .unit {
    fill: var(--muted);
    font: 600 11px var(--body);
    letter-spacing: 0.1em;
    text-transform: uppercase;
  }
  .finale .title {
    fill: var(--fg);
    font: 700 17px var(--display);
  }
</style>
