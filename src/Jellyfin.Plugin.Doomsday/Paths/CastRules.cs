using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.Doomsday.Paths;

/// <summary>A character in a title, as credited in the library's metadata.</summary>
/// <param name="PersonId">The actor's Jellyfin person item, for /Items/{id}/Images/Primary.</param>
/// <param name="Actor">Actor name.</param>
/// <param name="Character">Character's name, e.g. "Tony Stark".</param>
/// <param name="Alias">Hero name when credited as "Name / Alias", e.g. "Iron Man".</param>
/// <param name="HasPhoto">Whether the actor has a photo in the library.</param>
public sealed record CastMember(Guid PersonId, string Actor, string Character, string? Alias, bool HasPhoto = false);

/// <summary>A credit as read from the library, before cleanup.</summary>
/// <param name="PersonId">Person item id.</param>
/// <param name="Name">Actor name.</param>
/// <param name="Role">Raw role text, e.g. "Bruce Banner / The Hulk (voice)".</param>
/// <param name="IsActor">Whether the credit is an acting credit.</param>
/// <param name="Order">Billing order, lowest first.</param>
/// <param name="HasPhoto">Whether the actor has a photo in the library.</param>
public readonly record struct RawCredit(Guid PersonId, string Name, string? Role, bool IsActor, int? Order, bool HasPhoto = false);

/// <summary>Picks the top-billed characters for a title. Pure, so it's easy to test.</summary>
public static partial class CastRules
{
    /// <summary>How many characters to keep per title.</summary>
    public const int PerTitle = 8;

    private static readonly HashSet<string> NotCharacters = new(StringComparer.OrdinalIgnoreCase)
    {
        "himself", "herself", "themselves", "self", "narrator",
    };

    /// <summary>Top-billed acting credits with a named character, cleaned up and de-duplicated.</summary>
    /// <param name="credits">Credits in library order.</param>
    /// <param name="max">How many to keep.</param>
    /// <returns>Cast, best billed first.</returns>
    public static IReadOnlyList<CastMember> Pick(IEnumerable<RawCredit> credits, int max = PerTitle)
    {
        ArgumentNullException.ThrowIfNull(credits);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<CastMember>();
        foreach (var c in credits
            .Select((c, i) => (c, i))
            .Where(x => x.c.IsActor && !string.IsNullOrWhiteSpace(x.c.Role))
            .OrderBy(x => x.c.Order ?? int.MaxValue)
            .ThenBy(x => x.i)
            .Select(x => x.c))
        {
            var role = Parenthetical().Replace(c.Role!, string.Empty).Trim();
            if (role.Length == 0 || NotCharacters.Contains(role))
            {
                continue;
            }

            var split = role.Split(" / ", 2, StringSplitOptions.TrimEntries);
            var member = new CastMember(c.PersonId, c.Name, split[0], split.Length > 1 && split[1].Length > 0 ? split[1] : null, c.HasPhoto);
            if (seen.Add(Key(member)))
            {
                result.Add(member);
                if (result.Count == max)
                {
                    break;
                }
            }
        }

        return result;
    }

    /// <summary>A stable key for "the same character", preferring the hero name.</summary>
    /// <param name="member">Cast member.</param>
    /// <returns>Lowercase letters and digits only.</returns>
    public static string Key(CastMember member)
    {
        ArgumentNullException.ThrowIfNull(member);
        return NonAlnum().Replace((member.Alias ?? member.Character).ToLowerInvariant(), string.Empty);
    }

    [GeneratedRegex(@"\s*\([^)]*\)")]
    private static partial Regex Parenthetical();

    [GeneratedRegex("[^a-z0-9]")]
    private static partial Regex NonAlnum();
}
