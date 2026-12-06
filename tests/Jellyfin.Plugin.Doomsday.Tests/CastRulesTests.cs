using Jellyfin.Plugin.Doomsday.Paths;

namespace Jellyfin.Plugin.Doomsday.Tests;

public class CastRulesTests
{
    private static RawCredit Actor(string name, string? role, int? order = null) => new(Guid.NewGuid(), name, role, true, order);

    [Fact]
    public void SplitsHeroAliasFromCharacterName()
    {
        var cast = CastRules.Pick([Actor("Robert Downey Jr.", "Tony Stark / Iron Man", 0)]);
        var tony = Assert.Single(cast);
        Assert.Equal("Tony Stark", tony.Character);
        Assert.Equal("Iron Man", tony.Alias);
    }

    [Fact]
    public void KeepsSingleNameCharactersWithoutAlias()
    {
        var thor = Assert.Single(CastRules.Pick([Actor("Chris Hemsworth", "Thor", 0)]));
        Assert.Equal("Thor", thor.Character);
        Assert.Null(thor.Alias);
    }

    [Fact]
    public void OrdersByBillingAndCapsTheCount()
    {
        var credits = Enumerable.Range(0, 10).Select(i => Actor($"A{i}", $"Role {i}", 9 - i)).ToList();
        var cast = CastRules.Pick(credits, 3);
        Assert.Equal(["Role 9", "Role 8", "Role 7"], cast.Select(c => c.Character));
    }

    [Fact]
    public void DropsNonActingCreditsSelfRolesAndBlankRoles()
    {
        var cast = CastRules.Pick(
        [
            new RawCredit(Guid.NewGuid(), "Kevin Feige", "Producer", false, 0),
            Actor("Stan Lee", "Himself", 1),
            Actor("Extra", "  ", 2),
            Actor("Chris Evans", "Steve Rogers / Captain America", 3),
        ]);
        Assert.Equal(["Steve Rogers"], cast.Select(c => c.Character));
    }

    [Fact]
    public void StripsParentheticalNotes()
    {
        var hulk = Assert.Single(CastRules.Pick([Actor("Lou Ferrigno", "Hulk (voice) (uncredited)", 0)]));
        Assert.Equal("Hulk", hulk.Character);
    }

    [Fact]
    public void DeduplicatesTheSameHeroCreditedTwice()
    {
        var cast = CastRules.Pick([Actor("A", "Bruce Banner / The Hulk", 0), Actor("B", "The Hulk", 1)]);
        Assert.Single(cast);
    }

    [Fact]
    public void KeyPrefersAliasAndIgnoresPunctuation()
    {
        Assert.Equal("spiderman", CastRules.Key(new CastMember(Guid.Empty, "Tom Holland", "Peter Parker", "Spider-Man")));
        Assert.Equal("thor", CastRules.Key(new CastMember(Guid.Empty, "Chris Hemsworth", "Thor", null)));
    }
}
