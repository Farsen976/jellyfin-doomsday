using Jellyfin.Plugin.Doomsday.Packs;
using Jellyfin.Plugin.Doomsday.Paths;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Doomsday.Integrations;

/// <summary>
/// Puts a "Doomsday" button (with the mask mark) in the Jellyfin web app's header, using the
/// optional File Transformation plugin (github.com/IAmParadox27/jellyfin-plugin-file-transformation)
/// to add one script tag to index.html. The script is served by /Doomsday/header.js.
/// </summary>
public sealed class HeaderButtonRegistration : IHostedService
{
    /// <summary>Our transformation's id; stable so re-registering replaces it.</summary>
    internal static readonly Guid TransformationId = new("c5b0e2f4-7d1a-4f39-9a8e-d00d5da7f00d");

    private readonly ILogger<HeaderButtonRegistration> _logger;

    public HeaderButtonRegistration(ILogger<HeaderButtonRegistration> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        Sync();
        if (Plugin.Instance is not null)
        {
            Plugin.Instance.ConfigurationChanged += (_, _) => Sync();
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private void Sync()
    {
        try
        {
            var api = OptionalPlugins.FindType("Jellyfin.Plugin.FileTransformation", "Jellyfin.Plugin.FileTransformation.PluginInterface");
            if (api is null)
            {
                _logger.LogInformation("File Transformation isn't installed; no Doomsday button in the Jellyfin header");
                return;
            }

            if (HeaderButtons.Any())
            {
                OptionalPlugins.InvokeWithJson(api, "RegisterTransformation", new
                {
                    id = TransformationId,
                    // The exact name, not a regex: File Transformation runs only the first matching
                    // pipeline, so we must join the one Plugin Pages and others use for index.html.
                    fileNamePattern = "index.html",
                    callbackAssembly = typeof(HeaderInjection).Assembly.FullName,
                    callbackClass = typeof(HeaderInjection).FullName,
                    callbackMethod = nameof(HeaderInjection.Transform),
                });
                _logger.LogInformation("Added a Doomsday button to the Jellyfin header via File Transformation");
            }
            else
            {
                api.GetMethod("RemoveTransformation")?.Invoke(null, [TransformationId]);
            }
        }
#pragma warning disable CA1031 // An optional integration must never break server startup.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            _logger.LogWarning(ex, "Couldn't register with File Transformation; Doomsday is still available at /Doomsday/");
        }
    }
}

/// <summary>The buttons header.js draws: the main Doomsday button and any per-franchise ones.</summary>
public static class HeaderButtons
{
    /// <summary>Gets whether any header button is switched on.</summary>
    /// <returns>True if the script should be injected.</returns>
    public static bool Any()
    {
        var config = Plugin.Instance?.Configuration;
        return config is null || config.ShowInJellyfinHeader || config.HeaderPacks.Any(PathStateService.IsVisible);
    }

    /// <summary>Lists the buttons to draw, main button first.</summary>
    /// <param name="packs">Installed packs.</param>
    /// <returns>Buttons, as header.js expects them.</returns>
    public static IReadOnlyList<HeaderButton> For(PackRegistry packs)
    {
        ArgumentNullException.ThrowIfNull(packs);
        var config = Plugin.Instance?.Configuration;
        var buttons = new List<HeaderButton>();
        if (config?.ShowInJellyfinHeader ?? true)
        {
            buttons.Add(new HeaderButton(null, "Doomsday", "#5ce39a", "mask"));
        }

        foreach (var pack in packs.All)
        {
            if ((config?.HeaderPacks.Contains(pack.Id, StringComparer.OrdinalIgnoreCase) ?? false) && PathStateService.IsVisible(pack.Id))
            {
                var theme = pack.Theme ?? PackTheme.Default;
                buttons.Add(new HeaderButton(pack.Id, pack.ShortName ?? pack.Name, theme.Accent, theme.Emblem));
            }
        }

        return buttons;
    }
}

/// <summary>One header button.</summary>
/// <param name="Pack">Pack id it opens, or null for the main button (opens your franchises).</param>
/// <param name="Label">Text on the button.</param>
/// <param name="Accent">Colour, "#rrggbb".</param>
/// <param name="Emblem">Emblem file name.</param>
public sealed record HeaderButton(string? Pack, string Label, string Accent, string Emblem);

/// <summary>The File Transformation callback: adds our script to the web app's index.html.</summary>
public static class HeaderInjection
{
    internal const string ScriptTag = "<script src=\"../Doomsday/header.js\" defer></script>";

    /// <summary>Returns index.html with the header script added (once). Anything else comes back unchanged:
    /// File Transformation treats the pattern as a regex too, so web app chunks such as
    /// session-login-index-html.*.chunk.js also reach this callback.</summary>
    /// <param name="payload">The file as File Transformation passes it.</param>
    /// <returns>The transformed file.</returns>
    public static string Transform(IndexHtml payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        var html = payload.Contents ?? string.Empty;
        if (html.Contains(ScriptTag, StringComparison.Ordinal))
        {
            return html;
        }

        var end = html.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
        return end < 0 ? html : html.Insert(end, ScriptTag);
    }
}

/// <summary>File Transformation's callback payload: { "contents": "..." }.</summary>
public sealed class IndexHtml
{
    /// <summary>Gets or sets the file's current contents.</summary>
    public string? Contents { get; set; }
}
