<script lang="ts">
  import { onMount } from 'svelte';
  import { api, HttpError } from './lib/api';
  import { restoreSession, saveSession, signOut } from './lib/auth';
  import Login from './lib/Login.svelte';
  import NodeCard from './lib/NodeCard.svelte';
  import PathMap from './lib/PathMap.svelte';
  import PlaylistButton from './lib/PlaylistButton.svelte';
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
  const pct = $derived(path && path.Progress.Total ? Math.round((path.Progress.Watched / path.Progress.Total) * 100) : 0);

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

{#if phase === 'login'}
  <Login onsignedin={onSignedIn} />
{:else if phase === 'error'}
  <section class="message">
    <h1>Something went wrong</h1>
    <p>{error}</p>
    <button class="btn" onclick={() => location.reload()}>Try again</button>
  </section>
{:else if phase === 'loading' || !path || !pack}
  <section class="message" aria-busy="true"><p>Loading your path…</p></section>
{:else}
  <header>
    <div class="top">
      <div>
        <p class="eyebrow">{pack.Name}</p>
        <h1>{path.Route.Name}</h1>
      </div>
      {#if session?.userName && !embedded}
        <button class="who" onclick={doSignOut} title="Sign out">{session.userName}</button>
      {/if}
    </div>

    <nav class="routes" aria-label="Routes">
      {#each pack.Routes as r (r.Id)}
        <button class:active={r.Id === routeId} aria-pressed={r.Id === routeId} onclick={() => pickRoute(r.Id)}>
          {r.Name}<span>{r.Count}</span>
        </button>
      {/each}
    </nav>

    <div class="progress" aria-label="{path.Progress.Watched} of {path.Progress.Total} watched">
      <div class="bar"><div class="fill" style="width: {pct}%"></div></div>
      <p>
        <strong>{path.Progress.Watched}</strong> of {path.Progress.Total} watched ·
        {path.Progress.Owned} in your library
        {#if path.Route.Description}<span class="desc"> · {path.Route.Description}</span>{/if}
      </p>
    </div>

    <PlaylistButton token={session!.token} {packId} {routeId} owned={path.Progress.Owned} />
  </header>

  <main>
    <PathMap
      nodes={path.Nodes}
      nextUpKey={path.NextUpKey}
      finale={path.Finale}
      selectedKey={selected?.Key}
      onselect={(n) => (selected = n)}
    />
  </main>

  {#if selected}
    <NodeCard node={selected} onclose={() => (selected = null)} />
  {/if}
{/if}

<style>
  :global(.doomsday-embedded) header {
    position: static;
  }
  header {
    position: sticky;
    top: 0;
    z-index: 5;
    padding: max(14px, env(safe-area-inset-top)) max(16px, env(safe-area-inset-right)) 12px max(16px, env(safe-area-inset-left));
    background: linear-gradient(var(--bg) 70%, transparent);
    display: grid;
    gap: 12px;
    max-width: 800px;
    margin: 0 auto;
  }
  .top {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    gap: 12px;
  }
  .eyebrow {
    margin: 0;
    font-size: 12px;
    letter-spacing: 0.1em;
    text-transform: uppercase;
    color: var(--green);
  }
  h1 {
    margin: 2px 0 0;
    font-family: var(--display);
    font-size: clamp(24px, 5vw, 34px);
    line-height: 1.1;
  }
  .who {
    border: 1px solid var(--line);
    background: var(--panel);
    border-radius: 999px;
    padding: 6px 14px;
    color: var(--muted);
    cursor: pointer;
    white-space: nowrap;
  }
  .routes {
    display: flex;
    gap: 8px;
    overflow-x: auto;
    scrollbar-width: none;
  }
  .routes button {
    flex: none;
    display: inline-flex;
    align-items: center;
    gap: 8px;
    min-height: 38px;
    padding: 0 14px;
    border-radius: 999px;
    border: 1px solid var(--line);
    background: var(--bg-2);
    color: var(--muted);
    font-weight: 600;
    cursor: pointer;
  }
  .routes button span {
    font-size: 12px;
    color: var(--dim);
    font-variant-numeric: tabular-nums;
  }
  .routes button.active {
    background: var(--fg);
    color: var(--bg);
    border-color: var(--fg);
  }
  .routes button.active span {
    color: var(--bg);
    opacity: 0.6;
  }
  .progress p {
    margin: 6px 0 0;
    color: var(--muted);
    font-size: 13px;
  }
  .progress strong {
    color: var(--fg);
  }
  .bar {
    height: 8px;
    border-radius: 999px;
    background: var(--bg-2);
    border: 1px solid var(--line);
    overflow: hidden;
  }
  .fill {
    height: 100%;
    background: linear-gradient(90deg, var(--green-deep), var(--green));
    transition: width 0.4s ease;
  }
  main {
    max-width: 800px;
    margin: 0 auto;
    padding: 0 max(16px, env(safe-area-inset-right)) 40px max(16px, env(safe-area-inset-left));
  }
  .message {
    max-width: 420px;
    margin: 20vh auto 0;
    padding: 0 16px;
    text-align: center;
    color: var(--muted);
  }
  .message h1 {
    color: var(--fg);
  }
  @media (max-width: 520px) {
    .desc {
      display: none;
    }
  }
</style>
