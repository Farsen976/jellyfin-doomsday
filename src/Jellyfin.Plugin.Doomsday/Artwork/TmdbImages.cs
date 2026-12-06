using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.Doomsday.Artwork;

/// <summary>Sizes we download, small enough for tiles and portraits.</summary>
public enum TmdbImageSize
{
    /// <summary>Poster, 342px wide.</summary>
    Poster,

    /// <summary>Headshot, 185px wide.</summary>
    Profile,
}

/// <summary>Helpers for TMDB image URLs.</summary>
public static partial class TmdbImages
{
    /// <summary>
    /// TMDB providers return "original" size URLs (often 2000px+). Swap in a small size so the
    /// cache stays light: https://image.tmdb.org/t/p/original/x.jpg becomes /t/p/w342/x.jpg.
    /// Non-TMDB URLs are returned unchanged.
    /// </summary>
    /// <param name="url">Image URL.</param>
    /// <param name="size">Target size.</param>
    /// <returns>Resized URL.</returns>
    public static string Resize(string url, TmdbImageSize size)
    {
        ArgumentNullException.ThrowIfNull(url);
        var width = size == TmdbImageSize.Poster ? "w342" : "w185";
        return SizeSegment().Replace(url, $"image.tmdb.org/t/p/{width}/", 1);
    }

    [GeneratedRegex(@"image\.tmdb\.org/t/p/[^/]+/")]
    private static partial Regex SizeSegment();
}
