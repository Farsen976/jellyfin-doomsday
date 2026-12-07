using Jellyfin.Plugin.Doomsday.Covers;
using Jellyfin.Plugin.Doomsday.Packs;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class RouteCoversTests
{
    [Fact]
    public void EveryMcuRouteHasBothCovers()
    {
        var mcu = new PackRegistry().Get("mcu")!;
        foreach (var route in mcu.Routes.Keys)
        {
            Assert.True(RouteCovers.Exists("mcu", route, CoverShape.Square), $"no square cover for {route}");
            Assert.True(RouteCovers.Exists("mcu", route, CoverShape.Poster), $"no poster cover for {route}");
        }
    }

    [Fact]
    public void UnknownRoutesHaveNoCover() =>
        Assert.False(RouteCovers.Exists("mcu", "nope", CoverShape.Square));

    [Fact]
    public void ResourceNamesFollowTheConvention() =>
        Assert.Equal("covers/mcu-release-poster.jpg", RouteCovers.ResourceName("mcu", "release", CoverShape.Poster));
}
