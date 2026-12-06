<script lang="ts">
  import { posterUrl } from './api';
  import Emblem from './Emblem.svelte';
  import { daysUntil, formatDate, realmColors } from './phases';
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

  let width = $state(900);

  interface Placed {
    node: NodeState;
    i: number;
    x: number;
    y: number;
    tilt: number;
    labelLeft: boolean;
    lines: string[];
    color: string;
  }

  interface Realm {
    label: string;
    color: string;
    top: number;
    bottom: number;
    index: number;
  }

  const layout = $derived.by(() => {
    // No floor above the smallest phones; the board must never be wider than its box.
    const w = Math.max(240, Math.min(width, 980));
    const mobile = w < 600;
    const tw = mobile ? 74 : 104;
    const th = tw * 1.5;
    const step = mobile ? 158 : 196;
    const bannerH = mobile ? 96 : 124;
    const cx = w / 2;
    const amp = mobile ? w * 0.2 : Math.min(w * 0.26, 250);
    const colors = realmColors(nodes.map((n) => n.Group));

    const placed: Placed[] = [];
    const realms: Realm[] = [];
    let y = 24;
    let prev: string | undefined;
    nodes.forEach((node, i) => {
      if (node.Group && node.Group !== prev) {
        if (realms.length) realms[realms.length - 1].bottom = y - 10;
        realms.push({ label: node.Group, color: colors.get(node.Group)!, top: y, bottom: y, index: realms.length });
        y += bannerH;
      }
      prev = node.Group;
      const x = cx + amp * Math.sin(i * 0.78);
      const labelLeft = x > cx;
      const room = labelLeft ? x - tw / 2 - 18 : w - (x + tw / 2 + 18);
      placed.push({
        node,
        i,
        x,
        y: y + th / 2,
        tilt: (i % 2 ? 1 : -1) * (mobile ? 2 : 3),
        labelLeft,
        lines: wrap(node.Title, Math.max(9, Math.floor(room / (mobile ? 8.2 : 10.5)))),
        color: (node.Group && colors.get(node.Group)) || '#42e39b',
      });
      y += step;
    });
    if (realms.length) realms[realms.length - 1].bottom = y - step + th + 24;

    const fin = finale ? { x: cx, y: y + 40 } : null;
    const pts = placed.map((p) => [p.x, p.y] as [number, number]);
    if (fin) pts.push([fin.x, fin.y]);
    let lastWatched = -1;
    placed.forEach((p, i) => p.node.Status === 'watched' && (lastWatched = i));

    return {
      w,
      mobile,
      tw,
      th,
      h: fin ? fin.y + (mobile ? 170 : 200) : y + 20,
      placed,
      realms,
      fin,
      road: smooth(pts),
      // Light the road only between stops you've reached.
      lit: lastWatched >= 1 ? smooth(pts.slice(0, lastWatched + 1)) : '',
    };
  });

  // Catmull-Rom spline through the stops, as cubic Béziers.
  function smooth(pts: [number, number][]): string {
    if (pts.length < 2) return '';
    let d = `M${pts[0][0].toFixed(1)},${pts[0][1].toFixed(1)}`;
    for (let i = 0; i < pts.length - 1; i++) {
      const p0 = pts[Math.max(0, i - 1)];
      const p1 = pts[i];
      const p2 = pts[i + 1];
      const p3 = pts[Math.min(pts.length - 1, i + 2)];
      const c1 = [p1[0] + (p2[0] - p0[0]) / 6, p1[1] + (p2[1] - p0[1]) / 6];
      const c2 = [p2[0] - (p3[0] - p1[0]) / 6, p2[1] - (p3[1] - p1[1]) / 6];
      d += ` C${c1[0].toFixed(1)},${c1[1].toFixed(1)} ${c2[0].toFixed(1)},${c2[1].toFixed(1)} ${p2[0].toFixed(1)},${p2[1].toFixed(1)}`;
    }
    return d;
  }

  function wrap(title: string, max: number): string[] {
    const words = title.split(' ');
    const lines: string[] = [];
    let line = '';
    for (const word of words) {
      if ((line + ' ' + word).trim().length > max && line) {
        lines.push(line);
        line = word;
      } else line = (line + ' ' + word).trim();
    }
    if (line) lines.push(line);
    if (lines.length > 3) return [lines[0], lines[1], lines.slice(2).join(' ').slice(0, max - 1) + '…'];
    return lines;
  }

  const statusText: Record<NodeState['Status'], string> = {
    watched: 'Watched',
    inProgress: 'In progress',
    owned: 'Ready',
    missing: 'Not in library',
  };

  function key(e: KeyboardEvent, n: NodeState) {
    if (e.key === 'Enter' || e.key === ' ') {
      e.preventDefault();
      onselect(n);
    }
  }
</script>

<div class="map" bind:clientWidth={width}>
  <svg
    viewBox="0 0 {layout.w} {layout.h}"
    width={layout.w}
    height={layout.h}
    role="group"
    aria-label="Watch path, {nodes.length} stops"
    class:mobile={layout.mobile}
  >
    <defs>
      <clipPath id="dd-tile" clipPathUnits="objectBoundingBox">
        <rect width="1" height="1" rx="0.12" ry="0.08" />
      </clipPath>
      <linearGradient id="dd-locked" x1="0" y1="0" x2="0" y2="1">
        <stop offset="0" stop-color="#18252a" />
        <stop offset="1" stop-color="#0d1518" />
      </linearGradient>
      <linearGradient id="dd-shade" x1="0" y1="0" x2="0" y2="1">
        <stop offset="0.55" stop-color="#000" stop-opacity="0" />
        <stop offset="1" stop-color="#000" stop-opacity="0.65" />
      </linearGradient>
      <filter id="dd-glow" x="-50%" y="-50%" width="200%" height="200%">
        <feGaussianBlur stdDeviation="7" />
      </filter>
      <filter id="dd-shadow" x="-40%" y="-40%" width="180%" height="180%">
        <feDropShadow dx="0" dy="10" stdDeviation="9" flood-color="#000" flood-opacity="0.6" />
      </filter>
    </defs>

    <!-- Realms: one tinted band per phase, with a big watermark label. -->
    {#each layout.realms as r (r.label)}
      <g class="realm" style="--realm: {r.color}">
        <rect class="band" x="0" y={r.top} width={layout.w} height={r.bottom - r.top} rx="28" />
        <text class="watermark" x={r.index % 2 ? layout.w - 18 : 18} y={r.top + (layout.mobile ? 62 : 84)} text-anchor={r.index % 2 ? 'end' : 'start'}>
          {r.label}
        </text>
        <g transform="translate({r.index % 2 ? layout.w - 22 : 22},{r.top + 24})">
          <text class="realm-chip" text-anchor={r.index % 2 ? 'end' : 'start'}>REALM {r.index + 1}</text>
        </g>
      </g>
    {/each}

    <!-- The road: edge, asphalt, centre dashes, then the lit stretch you've watched. -->
    <path class="road-edge" d={layout.road} />
    <path class="road" d={layout.road} />
    <path class="road-dash" d={layout.road} />
    {#if layout.lit}
      <path class="road-lit-glow" d={layout.lit} filter="url(#dd-glow)" />
      <path class="road-lit" d={layout.lit} />
    {/if}

    {#each layout.placed as p (p.node.Key)}
      {@const n = p.node}
      {@const next = n.Key === nextUpKey}
      {@const s = next ? 1.14 : 1}
      <g
        class="stop {n.Status}"
        class:next
        class:selected={n.Key === selectedKey}
        style="--realm: {p.color}; --delay: {Math.min(p.i, 14) * 45}ms"
        transform="translate({p.x},{p.y})"
        role="button"
        tabindex="0"
        aria-label="{n.Title} ({n.Year}), {statusText[n.Status]}{next ? ', up next' : ''}"
        onclick={() => onselect(n)}
        onkeydown={(e) => key(e, n)}
      >
        <g class="tile" transform="rotate({p.tilt}) scale({s})">
          {#if next}
            <rect class="halo" x={-layout.tw / 2 - 10} y={-layout.th / 2 - 10} width={layout.tw + 20} height={layout.th + 20} rx="20" />
          {/if}
          <rect class="card" x={-layout.tw / 2} y={-layout.th / 2} width={layout.tw} height={layout.th} rx="12" filter="url(#dd-shadow)" />
          {#if n.ItemId && n.Status !== 'missing'}
            <image
              href={posterUrl(n.ItemId, layout.mobile ? 160 : 220)}
              x={-layout.tw / 2}
              y={-layout.th / 2}
              width={layout.tw}
              height={layout.th}
              preserveAspectRatio="xMidYMid slice"
              clip-path="url(#dd-tile)"
            />
            <rect x={-layout.tw / 2} y={-layout.th / 2} width={layout.tw} height={layout.th} rx="12" fill="url(#dd-shade)" />
          {:else}
            <g class="locked">
              <path d="M-9,-6 v-7 a9,9 0 0 1 18,0 v7 M-13,-6 h26 v20 h-26 z" />
              <text y={layout.th / 2 - 14} text-anchor="middle">{n.Year}</text>
            </g>
          {/if}
          {#if n.Status === 'inProgress' && n.Episodes && n.Episodes.Owned > 0}
            <rect class="prog-track" x={-layout.tw / 2 + 8} y={layout.th / 2 - 12} width={layout.tw - 16} height="5" rx="2.5" />
            <rect class="prog" x={-layout.tw / 2 + 8} y={layout.th / 2 - 12} width={Math.max(6, (layout.tw - 16) * (n.Episodes.Watched / n.Episodes.Owned))} height="5" rx="2.5" />
          {/if}
          <rect class="frame" x={-layout.tw / 2} y={-layout.th / 2} width={layout.tw} height={layout.th} rx="12" />
          {#if n.Status === 'watched'}
            <g class="seal" transform="translate({layout.tw / 2 - 4},{-layout.th / 2 + 4})">
              <circle r="14" />
              <path d="M-6,0 l4,4.5 l8,-9" />
            </g>
          {/if}
          {#if next}
            <g class="ribbon" transform="translate(0,{-layout.th / 2 - 4})">
              <rect x="-38" y="-13" width="76" height="22" rx="11" />
              <text text-anchor="middle" y="2.5">{n.Status === 'inProgress' ? 'CONTINUE' : 'UP NEXT'}</text>
            </g>
          {/if}
        </g>

        <g class="label" transform="translate({p.labelLeft ? -(layout.tw / 2 + 18) : layout.tw / 2 + 18},{-((p.lines.length - 1) * (layout.mobile ? 17 : 22)) / 2 - 6})">
          {#each p.lines as line, li (li)}
            <text class="title" text-anchor={p.labelLeft ? 'end' : 'start'} y={li * (layout.mobile ? 17 : 22)}>{line}</text>
          {/each}
          <text class="meta" text-anchor={p.labelLeft ? 'end' : 'start'} y={p.lines.length * (layout.mobile ? 17 : 22) + 2}>
            {n.Year}{n.Type === 'tv' ? ' · Series' : ''} · {statusText[n.Status]}
          </text>
        </g>
      </g>
    {/each}

    {#if finale && layout.fin}
      <g class="finale" transform="translate({layout.fin.x},{layout.fin.y})" role="img" aria-label="{finale.Title}, {daysUntil(finale.ReleaseDate)} days away">
        <circle class="finale-aura" r={layout.mobile ? 70 : 92} />
        <g transform="translate({layout.mobile ? -48 : -60},{layout.mobile ? -48 : -60})">
          <Emblem size={layout.mobile ? 96 : 120} />
        </g>
        <text class="finale-days" text-anchor="middle" y={layout.mobile ? 86 : 104}>{daysUntil(finale.ReleaseDate)} DAYS</text>
        <text class="finale-title" text-anchor="middle" y={layout.mobile ? 110 : 134}>{finale.Title}</text>
        <text class="finale-date" text-anchor="middle" y={layout.mobile ? 130 : 156}>{formatDate(finale.ReleaseDate)}</text>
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

  /* realms */
  .band {
    fill: color-mix(in srgb, var(--realm) 7%, transparent);
    stroke: color-mix(in srgb, var(--realm) 16%, transparent);
  }
  .watermark {
    font-family: var(--display);
    font-weight: 800;
    font-size: 76px;
    text-transform: uppercase;
    fill: color-mix(in srgb, var(--realm) 13%, transparent);
    letter-spacing: 0.02em;
  }
  .mobile .watermark {
    font-size: 46px;
  }
  .realm-chip {
    font: 700 11px var(--body);
    letter-spacing: 0.2em;
    fill: var(--realm);
  }

  /* road */
  .road-edge,
  .road,
  .road-dash,
  .road-lit,
  .road-lit-glow {
    fill: none;
    stroke-linecap: round;
    stroke-linejoin: round;
  }
  .road-edge {
    stroke: #060a0b;
    stroke-width: 36;
  }
  .road {
    stroke: #1a272b;
    stroke-width: 28;
  }
  .road-dash {
    stroke: #33464c;
    stroke-width: 3;
    stroke-dasharray: 14 14;
  }
  .road-lit {
    stroke: var(--green);
    stroke-width: 8;
    animation: draw 1.4s ease-out both;
    stroke-dasharray: 6000;
  }
  .road-lit-glow {
    stroke: var(--green);
    stroke-width: 20;
    opacity: 0.55;
  }
  .mobile .road-edge {
    stroke-width: 26;
  }
  .mobile .road {
    stroke-width: 20;
  }
  @keyframes draw {
    from {
      stroke-dashoffset: 6000;
    }
    to {
      stroke-dashoffset: 0;
    }
  }

  /* stops */
  .stop {
    cursor: pointer;
    outline: none;
    animation: rise 0.5s ease-out both;
    animation-delay: var(--delay);
  }
  @keyframes rise {
    from {
      opacity: 0;
      translate: 0 14px;
    }
  }
  .tile {
    transition: transform 0.2s ease;
  }
  .stop:hover .tile,
  .stop:focus-visible .tile {
    transform: scale(1.06);
  }
  .card {
    fill: url(#dd-locked);
  }
  .frame {
    fill: none;
    stroke: rgba(255, 255, 255, 0.18);
    stroke-width: 1.5;
  }
  .stop.owned .frame {
    stroke: rgba(255, 255, 255, 0.55);
    stroke-width: 2;
  }
  .stop.watched .frame {
    stroke: var(--green);
    stroke-width: 3;
  }
  .stop.inProgress .frame {
    stroke: var(--amber);
    stroke-width: 3;
  }
  .stop.missing .frame {
    stroke: color-mix(in srgb, var(--realm) 35%, transparent);
    stroke-dasharray: 5 5;
  }
  .stop.selected .frame,
  .stop:focus-visible .frame {
    stroke: #fff;
    stroke-width: 3;
  }
  .locked path {
    fill: none;
    stroke: color-mix(in srgb, var(--realm) 55%, #44545a);
    stroke-width: 2.6;
    stroke-linejoin: round;
  }
  .locked text {
    font: 700 12px var(--body);
    fill: var(--dim);
    letter-spacing: 0.08em;
  }
  .prog-track {
    fill: rgba(0, 0, 0, 0.6);
  }
  .prog {
    fill: var(--amber);
  }
  .seal circle {
    fill: var(--green);
    stroke: #04140c;
    stroke-width: 3;
  }
  .seal path {
    fill: none;
    stroke: #04140c;
    stroke-width: 3;
    stroke-linecap: round;
    stroke-linejoin: round;
  }
  .halo {
    fill: none;
    stroke: var(--green);
    stroke-width: 3;
    opacity: 0.9;
    animation: halo 2.2s ease-in-out infinite;
    filter: drop-shadow(0 0 12px var(--glow));
  }
  @keyframes halo {
    50% {
      opacity: 0.35;
    }
  }
  .ribbon rect {
    fill: var(--green);
  }
  .ribbon text {
    font: 800 11px var(--body);
    letter-spacing: 0.14em;
    fill: #04140c;
  }

  /* labels */
  .label .title {
    font-family: var(--display);
    font-weight: 800;
    font-size: 21px;
    text-transform: uppercase;
    letter-spacing: 0.01em;
    fill: var(--fg);
  }
  .mobile .label .title {
    font-size: 16px;
  }
  .stop.missing .label .title {
    fill: var(--muted);
  }
  .label .meta {
    font: 550 12px var(--body);
    fill: var(--muted);
  }
  .stop.watched .label .meta {
    fill: var(--green);
  }
  .stop.inProgress .label .meta {
    fill: var(--amber);
  }

  /* finale */
  .finale-aura {
    fill: rgba(66, 227, 155, 0.08);
    stroke: rgba(66, 227, 155, 0.25);
    stroke-dasharray: 4 8;
    animation: spin 40s linear infinite;
    transform-box: fill-box;
    transform-origin: center;
  }
  @keyframes spin {
    to {
      rotate: 360deg;
    }
  }
  .finale-days {
    font-family: var(--display);
    font-weight: 800;
    font-size: 34px;
    fill: var(--green);
  }
  .finale-title {
    font-family: var(--display);
    font-weight: 800;
    font-size: 22px;
    text-transform: uppercase;
    fill: var(--fg);
  }
  .finale-date {
    font: 550 13px var(--body);
    fill: var(--muted);
  }
</style>
