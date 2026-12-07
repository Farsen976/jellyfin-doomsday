namespace Jellyfin.Plugin.Doomsday.Api;

/// <summary>The signed-in user's franchise choice, plus what they own of each, for the picker.</summary>
/// <param name="Chosen">Pack ids they chose, or null if they haven't chosen yet.</param>
/// <param name="Owned">How many titles of each pack they have in the library, by pack id.</param>
public sealed record FranchiseChoice(IReadOnlyList<string>? Chosen, IReadOnlyDictionary<string, int> Owned);

/// <summary>A new franchise choice.</summary>
/// <param name="Packs">Pack ids to show, at least one.</param>
public sealed record FranchiseChoiceRequest(IReadOnlyList<string> Packs);

/// <summary>A franchise as the settings page lists it.</summary>
/// <param name="Id">Pack id.</param>
/// <param name="Name">Full name.</param>
/// <param name="ShortName">Short label.</param>
public sealed record AdminPack(string Id, string Name, string ShortName);
