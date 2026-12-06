using Jellyfin.Plugin.Doomsday.Integrations;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class HeaderInjectionTests
{
    [Fact]
    public void AddsTheScriptBeforeBodyCloses()
    {
        var html = HeaderInjection.Transform(new IndexHtml { Contents = "<html><body><div></div></body></html>" });
        Assert.Equal("<html><body><div></div>" + HeaderInjection.ScriptTag + "</body></html>", html);
    }

    [Fact]
    public void AddsItOnlyOnce()
    {
        var once = HeaderInjection.Transform(new IndexHtml { Contents = "<body></body>" });
        Assert.Equal(once, HeaderInjection.Transform(new IndexHtml { Contents = once }));
    }
}
