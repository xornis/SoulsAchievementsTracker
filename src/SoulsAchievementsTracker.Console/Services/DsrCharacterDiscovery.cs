using SoulsAchievementsTracker.Models;

namespace SoulsAchievementsTracker.Services;

public sealed record DsrCharacterSlot(string SlotName, string Name, int Level, int EntrySize, byte[] NormalizedData);
public sealed record DsrCharacterReadFailure(string SlotName, string Message);
public sealed record DsrCharacterDiscoveryResult(
    IReadOnlyList<DsrCharacterSlot> Characters,
    IReadOnlyList<DsrCharacterReadFailure> Failures,
    int EmptySlotCount);

public static class DsrCharacterDiscovery
{
    public static DsrCharacterSlot? FindBySlot(IEnumerable<DsrCharacterSlot> characters, string slotName) =>
        characters.FirstOrDefault(character => character.SlotName == slotName);

    public static DsrCharacterDiscoveryResult Discover(DsrSaveArchive archive)
    {
        ArgumentNullException.ThrowIfNull(archive);
        var characters = new List<DsrCharacterSlot>();
        var failures = new List<DsrCharacterReadFailure>();
        var emptySlotCount = 0;

        foreach (var slotName in archive.EntryNames.OrderBy(name => name, StringComparer.Ordinal))
        {
            try
            {
                var entry = archive.ReadEntry(slotName);
                var data = DsrUserData.DecryptAndNormalize(entry);
                var character = new DSRCharacter(data);
                if (!string.IsNullOrWhiteSpace(character.Name) && character.Level > 0)
                    characters.Add(new DsrCharacterSlot(slotName, character.Name, character.Level, entry.Length, data));
                else
                    emptySlotCount++;
            }
            catch (InvalidDataException exception)
            {
                failures.Add(new DsrCharacterReadFailure(slotName, exception.Message));
            }
        }

        return new DsrCharacterDiscoveryResult(characters, failures, emptySlotCount);
    }
}
