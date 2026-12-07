using System.Net.Mime;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Doomsday.Covers;

/// <summary>The cover shape: square for playlists, poster for collections.</summary>
public enum CoverShape
{
    /// <summary>1:1, as Jellyfin shows playlists.</summary>
    Square,

    /// <summary>2:3, as Jellyfin shows collections.</summary>
    Poster,
}

/// <summary>
/// Puts a route's cover on the playlist or collection made from it. Covers ship with the plugin as
/// covers/{pack}-{route}-{shape}.jpg; a route without one keeps Jellyfin's own collage.
/// </summary>
public sealed class RouteCovers
{
    private static readonly System.Reflection.Assembly PluginAssembly = typeof(RouteCovers).Assembly;

    private readonly IProviderManager _providerManager;
    private readonly ILogger<RouteCovers> _logger;

    public RouteCovers(IProviderManager providerManager, ILogger<RouteCovers> logger)
    {
        _providerManager = providerManager;
        _logger = logger;
    }

    /// <summary>The embedded resource name for a route's cover.</summary>
    /// <param name="packId">Pack id.</param>
    /// <param name="routeId">Route id.</param>
    /// <param name="shape">Shape.</param>
    /// <returns>Resource name.</returns>
    public static string ResourceName(string packId, string routeId, CoverShape shape) =>
        $"covers/{packId}-{routeId}-{(shape == CoverShape.Square ? "square" : "poster")}.jpg";

    /// <summary>Whether the plugin ships a cover for a route.</summary>
    /// <param name="packId">Pack id.</param>
    /// <param name="routeId">Route id.</param>
    /// <param name="shape">Shape.</param>
    /// <returns>True if there is one.</returns>
    public static bool Exists(string packId, string routeId, CoverShape shape) =>
        PluginAssembly.GetManifestResourceInfo(ResourceName(packId, routeId, shape)) is not null;

    /// <summary>
    /// Gives a playlist or collection its route cover the first time Doomsday sees it, including ones
    /// made before covers existed. Afterwards the item is left alone, so a cover someone uploads stays.
    /// </summary>
    /// <param name="item">The playlist or collection.</param>
    /// <param name="packId">Pack id.</param>
    /// <param name="routeId">Route id.</param>
    /// <param name="shape">Shape.</param>
    /// <param name="ct">Cancellation.</param>
    /// <returns>True if the cover was set.</returns>
    public async Task<bool> ApplyOnceAsync(BaseItem item, string packId, string routeId, CoverShape shape, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(item);
        var plugin = Plugin.Instance;
        if (plugin is null || plugin.Configuration.CoveredItems.Contains(item.Id))
        {
            return false;
        }

        if (!await ApplyAsync(item, packId, routeId, shape, replace: true, ct).ConfigureAwait(false))
        {
            return false;
        }

        lock (plugin)
        {
            plugin.Configuration.CoveredItems.Add(item.Id);
            plugin.SaveConfiguration();
        }

        return true;
    }

    /// <summary>
    /// Sets the route's cover as the item's primary image, unless the item already has a primary
    /// image and <paramref name="replace"/> is false.
    /// </summary>
    /// <param name="item">The playlist or collection.</param>
    /// <param name="packId">Pack id.</param>
    /// <param name="routeId">Route id.</param>
    /// <param name="shape">Shape.</param>
    /// <param name="replace">Whether to replace an existing primary image.</param>
    /// <param name="ct">Cancellation.</param>
    /// <returns>True if the cover was set.</returns>
    public async Task<bool> ApplyAsync(BaseItem item, string packId, string routeId, CoverShape shape, bool replace, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!replace && item.HasImage(ImageType.Primary, 0))
        {
            return false;
        }

        var stream = PluginAssembly.GetManifestResourceStream(ResourceName(packId, routeId, shape));
        if (stream is null)
        {
            return false;
        }

        try
        {
            // SaveImage takes ownership of the stream.
            await _providerManager.SaveImage(item, stream, MediaTypeNames.Image.Jpeg, ImageType.Primary, null, ct).ConfigureAwait(false);
            await item.UpdateToRepositoryAsync(ItemUpdateType.ImageUpdate, ct).ConfigureAwait(false);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A cover is a nicety; never fail the playlist over it.
            _logger.LogWarning(ex, "Couldn't set the cover on {Name}", item.Name);
            return false;
        }
    }
}
