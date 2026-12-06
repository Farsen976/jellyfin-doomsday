<script lang="ts">
  import { onMount } from 'svelte';
  import { api, HttpError } from './lib/api';
  import { restoreSession, saveSession, signOut } from './lib/auth';
  import Login from './lib/Login.svelte';
  import NodeCard from './lib/NodeCard.svelte';
  import PathMap from './lib/PathMap.svelte';
  import PlaylistButton from './lib/PlaylistButton.svelte';
  import Hero from './lib/Hero.svelte';
  import Emblem from './lib/Emblem.svelte';
  import type { NodeState, PackSummary, PathState, Session } from './lib/types';

  let { embedded = false }: { embedded?: boolean } = $props();

  const ROUTE_KEY = 'doomsday_route';

  let session = $state<Session | null>(null);
  let phase = $state<'loading' | 'login' | 'ready' | 'error'>('loading');
  let error = $state<string | null>(null);
  let packs = $state<PackSummary[]>([]);
  let packId = $state('mcu');
  let routeId = $state(readRoute());
  let path = $state<PathState | null>(null);
  let selected = $state<NodeState | null>(null);

  const pack = $derived(packs.find((p) => p.Id === packId) ?? packs[0]);
  const nextUp = $derived(path?.Nodes.find((n) => n.Key === path?.NextUpKey));

  function readRoute(): string {
    try {
      return localStorage.getItem(ROUTE_KEY) ?? 'release';
    } catch {
      return 'release';
    }
  }

  onMount(async () => {
    try {
      session = await restoreSession();
      if (!session) {
        phase = 'login';
        return;
      }
      await loadPacks();
    } catch (e) {
      fail(e);
    }
  });

  async function onSignedIn(s: Session) {
    saveSession(s);
    session = s;
    await loadPacks();
  }

  async function loadPacks() {
    phase = 'loading';
    packs = await api.packs(session!.token);
    if (!packs.length) throw new Error('No path packs are installed.');
    if (!packs.some((p) => p.Id === packId)) packId = packs[0].Id;
    const p = packs.find((x) => x.Id === packId)!;
    if (!p.Routes.some((r) => r.Id === routeId)) routeId = p.Routes[0].Id;
    await loadRoute();
    phase = 'ready';
  }

  async function loadRoute() {
    try {
      path = await api.route(session!.token, packId, routeId);
      error = null;
    } catch (e) {
      fail(e);
    }
  }

  async function pickRoute(id: string) {
    routeId = id;
    selected = null;
    try {
      localStorage.setItem(ROUTE_KEY, id);
    } catch {
      /* ignore */
    }
    await loadRoute();
  }

  function fail(e: unknown) {
    if (e instanceof HttpError && e.status === 401) {
      signOut();
      session = null;
      phase = 'login';
      return;
    }
    error = e instanceof Error ? e.message : String(e);
    phase = 'error';
  }

  function doSignOut() {
    signOut();
    session = null;
    path = null;
    phase = 'login';
  }
</script>

<div class="app" class:embedded>
  {#if !embedded}
    <div class="sky" aria-hidden="true"></div>
  {/if}

  {#if phase === 'login'}
    <Login onsignedin={onSignedIn} />
  {:else if phase === 'error'}
    <section class="message">
      <Emblem size={72} />
      <h1>Something went wrong</h1>
      <p>{error}</p>
      <button class="btn" onclick={() => location.reload()}>Try again</button>
    </section>
  {:else if phase === 'loading' || !path || !pack}
    <section class="message" aria-busy="true">
      <div class="loading-emblem"><Emblem size={72} /></div>
      <p>Charting your path…</p>
    </section>
  {:else}
    {#if !embedded}
      <nav class="brandbar">
        <span class="brand"><Emblem size={26} glow={false} /> Doomsday</span>
        {#if session?.userName}
          <button class="who" onclick={doSignOut} title="Sign out">{session.userName}</button>
        {/if}
      </nav>
    {/if}

    <div class="page">
      <Hero packName={pack.Name} {path} {nextUp} onopen={(n) => (selected = n)} />

      <div class="controls">
        <div class="routes" role="tablist" aria-label="Routes">
          {#each pack.Routes as r (r.Id)}
            <button role="tab" class:active={r.Id === routeId} aria-selected={r.Id === routeId} onclick={() => pickRoute(r.Id)}>
              <span class="r-name">{r.Name}</span>
              <span class="r-count">{r.Count}</span>
            </button>
          {/each}
        </div>
        <PlaylistButton token={session!.token} {packId} {routeId} owned={path.Progress.Owned} />
      </div>

      <section class="board" aria-label="Map">
        <PathMap
          nodes={path.Nodes}
          nextUpKey={path.NextUpKey}
          finale={path.Finale}
          selectedKey={selected?.Key}
          onselect={(n) => (selected = n)}
        />
      </section>
    </div>

    {#if selected}
      <NodeCard node={selected} onclose={() => (selected = null)} />
    {/if}
  {/if}
</div>

<style>
  .app {
    position: relative;
    min-height: 100vh;
    isolation: isolate;
  }
  .app.embedded {
    min-height: 0;
  }
  .sky {
    position: fixed;
    inset: 0;
    z-index: -1;
    background:
      radial-gradient(1px 1px at 12% 18%, rgba(255, 255, 255, 0.55), transparent 60%),
      radial-gradient(1px 1px at 72% 9%, rgba(255, 255, 255, 0.45), transparent 60%),
      radial-gradient(1.5px 1.5px at 38% 42%, rgba(255, 255, 255, 0.35), transparent 60%),
      radial-gradient(1px 1px at 88% 56%, rgba(255, 255, 255, 0.4), transparent 60%),
      radial-gradient(1px 1px at 22% 74%, rgba(255, 255, 255, 0.35), transparent 60%),
      radial-gradient(1.5px 1.5px at 61% 83%, rgba(255, 255, 255, 0.3), transparent 60%),
      radial-gradient(900px 520px at 85% -8%, rgba(66, 227, 155, 0.16), transparent 70%),
      radial-gradient(800px 600px at -10% 30%, rgba(80, 120, 255, 0.1), transparent 70%),
      linear-gradient(180deg, #0a1114 0%, #070b0d 55%, #050809 100%);
    background-size: 340px 340px, 420px 420px, 380px 380px, 460px 460px, 400px 400px, 520px 520px, auto, auto, auto;
  }
  .brandbar {
    display: flex;
    align-items: center;
    justify-content: space-between;
    max-width: 1080px;
    margin: 0 auto;
    padding: max(14px, env(safe-area-inset-top)) max(18px, env(safe-area-inset-right)) 0 max(18px, env(safe-area-inset-left));
  }
  .brand {
    display: inline-flex;
    align-items: center;
    gap: 10px;
    font-family: var(--display);
    font-weight: 800;
    font-size: 20px;
    letter-spacing: 0.14em;
    text-transform: uppercase;
  }
  .who {
    border: 1px solid var(--line-strong);
    background: rgba(255, 255, 255, 0.04);
    border-radius: 999px;
    padding: 6px 14px;
    color: var(--muted);
    cursor: pointer;
    font-size: 13px;
  }
  .page {
    max-width: 1080px;
    margin: 0 auto;
    padding: 22px max(18px, env(safe-area-inset-right)) 64px max(18px, env(safe-area-inset-left));
    display: grid;
    /* minmax(0, …) so no child's minimum width can stretch the page past the screen */
    grid-template-columns: minmax(0, 1fr);
    gap: 22px;
  }
  .embedded .page {
    padding-top: 24px;
  }
  .controls {
    container: controls / inline-size;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 14px 20px;
    flex-wrap: wrap;
  }
  .routes {
    display: inline-flex;
    gap: 4px;
    padding: 4px;
    border-radius: 999px;
    background: rgba(255, 255, 255, 0.04);
    border: 1px solid var(--line);
    max-width: 100%;
    overflow-x: auto;
    scrollbar-width: none;
  }
  .routes button {
    flex: none;
    display: inline-flex;
    align-items: baseline;
    gap: 8px;
    min-height: 40px;
    padding: 0 16px;
    border: 0;
    border-radius: 999px;
    background: transparent;
    color: var(--muted);
    cursor: pointer;
    transition: background 0.15s ease, color 0.15s ease;
  }
  .routes button:hover {
    color: var(--fg);
  }
  .r-name {
    font-family: var(--display);
    font-weight: 800;
    font-size: 18px;
    letter-spacing: 0.04em;
    text-transform: uppercase;
    line-height: 40px;
  }
  .r-count {
    font-size: 12px;
    font-weight: 650;
    color: var(--dim);
    font-variant-numeric: tabular-nums;
  }
  .routes button.active {
    background: var(--fg);
    color: #071012;
  }
  .routes button.active .r-count {
    color: rgba(7, 16, 18, 0.55);
  }
  /* Narrow: the three routes share the full width instead of scrolling sideways. */
  @container controls (max-width: 520px) {
    .routes {
      display: flex;
      width: 100%;
    }
    .routes button {
      flex: 1 1 0;
      min-width: 0;
      justify-content: center;
      padding: 6px 6px;
      min-height: 44px;
    }
    .r-name {
      font-size: 15px;
      line-height: 1.05;
      text-align: center;
      white-space: normal;
      text-wrap: balance;
    }
    .r-count {
      display: none;
    }
  }
  .board {
    border-radius: 28px;
    padding: 18px 8px 8px;
    background: linear-gradient(180deg, rgba(14, 22, 25, 0.75), rgba(9, 14, 16, 0.4));
    border: 1px solid var(--line);
    overflow: hidden;
  }
  .message {
    display: grid;
    justify-items: center;
    gap: 10px;
    max-width: 420px;
    margin: 18vh auto 0;
    padding: 0 18px;
    text-align: center;
    color: var(--muted);
  }
  .message h1 {
    margin: 6px 0 0;
    font-family: var(--display);
    font-weight: 800;
    text-transform: uppercase;
    color: var(--fg);
  }
  .loading-emblem {
    animation: breathe 1.6s ease-in-out infinite;
  }
  @keyframes breathe {
    50% {
      opacity: 0.45;
      transform: scale(0.96);
    }
  }
  @media (max-width: 600px) {
    .board {
      border-radius: 20px;
      padding: 12px 0 4px;
      margin: 0 -6px;
    }
    .r-name {
      font-size: 16px;
    }
    .routes button {
      padding: 0 12px;
    }
  }
</style>
