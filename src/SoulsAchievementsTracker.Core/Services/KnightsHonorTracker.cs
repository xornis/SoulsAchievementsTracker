namespace SoulsAchievementsTracker.Services;

public enum KnightsHonorState
{
    Collected,
    Missing,
    Unknown
}

public sealed record KnightsHonorVariantRoot(uint ItemIdRoot, bool IsConfirmed = true);

public sealed record KnightsHonorRequirement(string Name, DsrInventoryCategory Category, IReadOnlyList<KnightsHonorVariantRoot> VariantRoots);

public sealed record KnightsHonorRequirementResult(KnightsHonorRequirement Requirement, KnightsHonorState State, IReadOnlyList<uint> MatchingItemIds);

public sealed record KnightsHonorProgress(IReadOnlyList<KnightsHonorRequirementResult> Requirements)
{
    public int CollectedCount => Requirements.Count(result => result.State == KnightsHonorState.Collected);
    public int MissingCount => Requirements.Count(result => result.State == KnightsHonorState.Missing);
    public int UnknownCount => Requirements.Count(result => result.State == KnightsHonorState.Unknown);
    public int ConfirmedCount => CollectedCount + MissingCount;
    public int TotalCount => Requirements.Count;
    public double Percentage => ConfirmedCount == 0 ? 0 : CollectedCount * 100d / ConfirmedCount;
}

public sealed record KnightsHonorDisputedItem(string Name, uint BaseItemId, DsrInventoryCategory Category);

/// <summary>Maps the provisional 47 Knight's Honor items to DSR inventory IDs and evaluates current inventory.</summary>
/// <remarks>
/// Requirement names come from the project research document. IDs and the root + path/level encoding were checked
/// against Save File Analyzer's DS1/DSR item references; this is an achievement-specific mapping, not a copied item table.
/// </remarks>
public static class KnightsHonorTracker
{
    private static readonly IReadOnlyList<KnightsHonorRequirement> Requirements = new[]
    {
        Requirement("Moonlight Butterfly Horn", 1052000, 1053000),
        Requirement("Crystal Ring Shield", 1411000, 1412000, 1413000, 1414000),
        Requirement("Quelaag's Furysword", 406000),
        Requirement("Chaos Blade", 503000),
        Requirement("Golem Axe", 704000),
        Requirement("Dragon Bone Fist", 903000),
        Requirement("Dragonslayer Spear", 1051000, 1054000),
        Requirement("Smough's Hammer", 856000, 857000),
        Requirement("Darkmoon Bow", 1205000),
        Requirement("Tin Darkmoon Catalyst", 1304000),
        Requirement("Lifehunt Scythe", 1151000),
        Requirement("Great Lord Greatsword", 314000, 315000),
        Requirement("Greatsword of Artorias", 307000),
        Requirement("Greatsword of Artorias (Cursed)", 311000, new KnightsHonorVariantRoot(312000, IsConfirmed: false)),
        Requirement("Greatshield of Artorias", 1507000, 1508000, 1509000, 1510000),

        Requirement("Drake Sword", 211000),
        Requirement("Dragon King Greataxe", 752000),
        Requirement("Dragon Greatsword", 354000),
        Requirement("Priscilla's Dagger", 104000),
        Requirement("Moonlight Greatsword", 309000),

        Requirement("Astora's Straight Sword", 209000),
        Requirement("Dragon Crest Shield", 1457000),
        Requirement("Black Iron Greatshield", 9003000),
        Requirement("Dragon Tooth", 854000),
        Requirement("Havel's Greatshield", 1505000),
        Requirement("Dragonslayer Greatbow", 1203000),
        Requirement("Velka's Rapier", 603000),
        Requirement("Bloodshield", 9002000),
        Requirement("Effigy Shield", 9000000),

        Requirement("Gravelord Sword", 453000),
        Requirement("Dark Hand", 904000),

        Requirement("Black Knight Sword", 310000),
        Requirement("Black Knight Greatsword", 355000),
        Requirement("Black Knight Greataxe", 753000),
        Requirement("Black Knight Halberd", 1105000),
        Requirement("Black Knight Shield", 1474000),
        Requirement("Channeler's Trident", 1004000),
        Requirement("Crest Shield", 1456000),
        Requirement("Stone Greatsword", 306000),
        Requirement("Stone Greatshield", 1503000),
        Requirement("Silver Knight Straight Sword", 208000),
        Requirement("Silver Knight Spear", 1006000),
        Requirement("Silver Knight Shield", 1473000),
        Requirement("Giant's Halberd", 1101000),
        Requirement("Crescent Axe", 702000),
        Requirement("Grant", 851000),
        Requirement("Sanctus", 9001000)
    };

    /// <summary>Items excluded from the provisional 47 and intentionally not included in progress.</summary>
    public static IReadOnlyList<KnightsHonorDisputedItem> DisputedItems { get; } = new[]
    {
        new KnightsHonorDisputedItem("Gargoyle Tail Axe", 705000, DsrInventoryCategory.Weapon),
        new KnightsHonorDisputedItem("Demon's Catalyst", 1307000, DsrInventoryCategory.Weapon),
        new KnightsHonorDisputedItem("Izalith Catalyst", 1308000, DsrInventoryCategory.Weapon)
    };

    public static IReadOnlyList<KnightsHonorRequirement> AllRequirements => Requirements;

    /// <param name="inventory">Parsed inventory, or null when inventory parsing was unavailable or incomplete.</param>
    public static KnightsHonorProgress Evaluate(IReadOnlyCollection<DsrInventoryEntry>? inventory)
    {
        var results = Requirements.Select(requirement => EvaluateRequirement(requirement, inventory)).ToArray();
        return new KnightsHonorProgress(results);
    }

    private static KnightsHonorRequirementResult EvaluateRequirement(KnightsHonorRequirement requirement, IReadOnlyCollection<DsrInventoryEntry>? inventory)
    {
        if (inventory is null)
            return new KnightsHonorRequirementResult(requirement, KnightsHonorState.Unknown, Array.Empty<uint>());

        var matches = inventory
            .Where(entry => entry.Category == requirement.Category && requirement.VariantRoots.Any(root => GetVariantRoot(entry.ItemId) == root.ItemIdRoot))
            .Select(entry => entry.ItemId)
            .Distinct()
            .ToArray();
        var hasConfirmedMatch = requirement.VariantRoots.Any(root => root.IsConfirmed && matches.Any(itemId => GetVariantRoot(itemId) == root.ItemIdRoot));
        var state = hasConfirmedMatch
            ? KnightsHonorState.Collected
            : requirement.VariantRoots.Any(root => !root.IsConfirmed)
                ? KnightsHonorState.Unknown
                : KnightsHonorState.Missing;

        return new KnightsHonorRequirementResult(requirement, state, matches);
    }

    // Save File Analyzer's ds1_resolve separates each 1,000-ID family from its path/level suffix.
    // This intentionally identifies the family without asserting that every path/level combination is legal.
    private static uint GetVariantRoot(uint itemId) => itemId - itemId % 1000;

    private static KnightsHonorRequirement Requirement(string name, params uint[] roots) =>
        new(name, DsrInventoryCategory.Weapon, roots.Select(root => new KnightsHonorVariantRoot(root)).ToArray());

    private static KnightsHonorRequirement Requirement(string name, uint firstRoot, KnightsHonorVariantRoot secondRoot) =>
        new(name, DsrInventoryCategory.Weapon, new[] { new KnightsHonorVariantRoot(firstRoot), secondRoot });
}
