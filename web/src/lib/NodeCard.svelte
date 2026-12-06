<script lang="ts">
  import { itemUrl, posterUrl } from './api';
  import type { NodeState } from './types';

  let { node, onclose }: { node: NodeState; onclose: () => void } = $props();

  const statusLine = $derived.by(() => {
    switch (node.Status) {
      case 'watched':
        return 'Watched';
      case 'inProgress':
        return node.Episodes ? `${node.Episodes.Watched} of ${node.Episodes.Owned} episodes watched` : 'Started';
      case 'owned':
        return node.Episodes ? `${node.Episodes.Owned} episodes ready to watch` : 'Ready to watch';
      default:
        return 'Not in your library yet';
    }
  });

  const seasons = $derived(node.Seasons?.length ? `Season ${node.Seasons.join(', ')}` : null);
</script>

<svelte:window onkeydown={(e) => e.key === 'Escape' && onclose()} />

<div class="scrim" onclick={onclose} aria-hidden="true"></div>
<div class="card {node.Status}" role="dialog" aria-modal="true" aria-labelledby="card-title">
  {#if node.ItemId && node.Status !== 'missing'}
    <img src={posterUrl(node.ItemId, 240)} alt="" />
  {/if}
  <div class="body">
    <h2 id="card-title">{node.Title}</h2>
    <p class="meta">{node.Year}{node.Group ? ` · ${node.Group}` : ''}{seasons ? ` · ${seasons}` : ''}</p>
    <p class="status">{statusLine}</p>
    <div class="actions">
      {#if node.ItemId && node.Status !== 'missing'}
        <a class="btn primary" href={itemUrl(node.ItemId)} target="_top">Open in Jellyfin</a>
      {/if}
      <button class="btn" onclick={onclose}>Close</button>
    </div>
  </div>
</div>

<style>
  .scrim {
    position: fixed;
    inset: 0;
    background: rgba(0, 0, 0, 0.5);
    z-index: 10;
  }
  .card {
    position: fixed;
    left: 50%;
    bottom: max(16px, env(safe-area-inset-bottom));
    transform: translateX(-50%);
    width: min(520px, calc(100% - 32px));
    z-index: 11;
    display: flex;
    gap: 16px;
    padding: 16px;
    border-radius: var(--radius);
    background: var(--panel);
    border: 1px solid var(--line);
    box-shadow: 0 20px 60px rgba(0, 0, 0, 0.5);
    animation: up 0.18s ease-out;
  }
  @keyframes up {
    from {
      transform: translate(-50%, 16px);
      opacity: 0;
    }
  }
  img {
    width: 96px;
    aspect-ratio: 2 / 3;
    object-fit: cover;
    border-radius: 10px;
    flex: none;
  }
  .body {
    min-width: 0;
    display: grid;
    gap: 4px;
    align-content: start;
  }
  h2 {
    margin: 0;
    font-family: var(--display);
    font-size: 20px;
    line-height: 1.2;
  }
  .meta {
    margin: 0;
    color: var(--muted);
    font-size: 13px;
  }
  .status {
    margin: 6px 0 0;
    font-weight: 600;
  }
  .watched .status {
    color: var(--green);
  }
  .inProgress .status {
    color: var(--amber);
  }
  .missing .status {
    color: var(--muted);
  }
  .actions {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
    margin-top: 10px;
  }
</style>
