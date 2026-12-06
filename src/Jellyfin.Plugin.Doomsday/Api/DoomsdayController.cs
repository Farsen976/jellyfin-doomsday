using System.Net.Mime;
using System.Reflection;
using MediaBrowser.Controller.Library;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace Jellyfin.Plugin.Doomsday.Api;

/// <summary>
/// Serves the map web app and its JSON API under /Doomsday.
/// </summary>
[ApiController]
[Route("Doomsday")]
public class DoomsdayController : ControllerBase
{
    private const string WebPrefix = "web/";
    private static readonly Assembly PluginAssembly = typeof(DoomsdayController).Assembly;
    private static readonly FileExtensionContentTypeProvider ContentTypes = new();
    private static readonly HashSet<string> WebResources = PluginAssembly
        .GetManifestResourceNames()
        .Where(n => n.StartsWith(WebPrefix, StringComparison.Ordinal))
        .ToHashSet(StringComparer.Ordinal);

    private readonly IUserManager _userManager;

    public DoomsdayController(IUserManager userManager)
    {
        _userManager = userManager;
    }

    /// <summary>Returns the signed-in Jellyfin user, resolved from the request token.</summary>
    /// <returns>The user's id and name.</returns>
    [HttpGet("api/me")]
    [Authorize]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<MeResponse> GetMe()
    {
        var userId = User.GetJellyfinUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var user = _userManager.GetUserById(userId.Value);
        if (user is null)
        {
            return Unauthorized();
        }

        return new MeResponse(userId.Value, user.Username);
    }

    /// <summary>Serves the web app. Unknown paths fall back to index.html for client-side routing.</summary>
    /// <param name="path">Path below /Doomsday/.</param>
    /// <returns>The embedded file.</returns>
    [HttpGet("")]
    [HttpGet("{**path}")]
    [AllowAnonymous]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult GetWebFile(string? path)
    {
        // Relative asset URLs only resolve against a trailing slash.
        if (string.IsNullOrEmpty(path) && !Request.Path.Value!.EndsWith('/'))
        {
            return Redirect(Request.PathBase + Request.Path + "/" + Request.QueryString);
        }

        var name = WebPrefix + (string.IsNullOrEmpty(path) ? "index.html" : path);
        if (path is not null && path.StartsWith("api/", StringComparison.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        if (!WebResources.Contains(name))
        {
            // Asset requests (with an extension) 404; app routes get the shell.
            if (Path.HasExtension(name))
            {
                return NotFound();
            }

            name = WebPrefix + "index.html";
        }

        var stream = PluginAssembly.GetManifestResourceStream(name);
        if (stream is null)
        {
            return NotFound();
        }

        if (!ContentTypes.TryGetContentType(name, out var contentType))
        {
            contentType = MediaTypeNames.Application.Octet;
        }

        // Hashed asset names can be cached forever; the shell must revalidate.
        Response.Headers.CacheControl = name.EndsWith("index.html", StringComparison.Ordinal)
            ? "no-cache"
            : "public, max-age=31536000, immutable";
        return File(stream, contentType);
    }
}
