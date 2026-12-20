using SoulsAchievementsTracker.Services;
using SoulsAchievementsTracker.Models;

namespace SoulsAchievementsTracker
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            if (!TryGetUserDataName(args, out var userDataName))
                return;

            var saveFilePath = FindSaveFile();
            if (saveFilePath == null)
            {
                Console.WriteLine("Save discovery: FAILED (no .sl2 or .co2 file found).");
                return;
            }

            var normalizedCharacterData = ReadNormalizedCharacterData(saveFilePath, userDataName);
            if (normalizedCharacterData is null)
                return;

            var character = new DSRCharacter(normalizedCharacterData);
            PrintCharacterInformation(character);
            PrintKnightsHonorProgress(normalizedCharacterData);
        }

        private static bool TryGetUserDataName(string[] args, out string userDataName)
        {
            if (args.Length > 1 || (args.Length == 1 && !IsUserDataEntryName(args[0])))
            {
                Console.WriteLine("Usage: SoulsAchievementsTracker.Console [USER_DATA###]");
                userDataName = string.Empty;
                return false;
            }

            userDataName = args.Length == 1 ? args[0] : "USER_DATA000";
            return true;
        }

        private static byte[]? ReadNormalizedCharacterData(string saveFilePath, string userDataName)
        {
            var fileInfo = new FileInfo(saveFilePath);
            Console.WriteLine("═══ SAVE READ DIAGNOSTICS ═══");
            Console.WriteLine($"Save discovery: SUCCESS");
            Console.WriteLine($"Path: {fileInfo.FullName}");
            Console.WriteLine($"Format: DSR {fileInfo.Extension.ToLowerInvariant()} / BND4 reader");
            Console.WriteLine($"Metadata: {fileInfo.Length:N0} bytes; modified {fileInfo.LastWriteTime:O}");
            Console.WriteLine($"Character slot: {userDataName}");

            byte[] saveData;
            try
            {
                saveData = File.ReadAllBytes(saveFilePath);
                Console.WriteLine($"File read: SUCCESS ({saveData.Length:N0} bytes)");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"File read: FAILED ({exception.Message})");
                return null;
            }

            DsrSaveArchive bnd;
            try
            {
                bnd = DsrSaveArchive.Read(saveData);
                Console.WriteLine($"BND4 parse: SUCCESS ({bnd.EntryNames.Count} entries: {string.Join(", ", bnd.EntryNames)})");
            }
            catch (InvalidDataException exception)
            {
                Console.WriteLine($"BND4 parse: FAILED ({exception.Message})");
                return null;
            }

            byte[] userData;
            try
            {
                userData = bnd.ReadEntry(userDataName);
                Console.WriteLine($"{userDataName} read: SUCCESS ({userData.Length:N0} bytes)");
            }
            catch (KeyNotFoundException)
            {
                Console.WriteLine($"{userDataName} read: FAILED (entry not found)");
                return null;
            }

            byte[] normalizedCharacterData;
            try
            {
                normalizedCharacterData = DsrUserData.DecryptAndNormalize(userData);
                Console.WriteLine($"Checksum/decryption/normalization: SUCCESS ({normalizedCharacterData.Length:N0}-byte payload)");
            }
            catch (InvalidDataException exception)
            {
                Console.WriteLine($"Checksum/decryption/normalization: FAILED ({exception.Message})");
                return null;
            }

            return normalizedCharacterData;
        }

        private static void PrintCharacterInformation(DSRCharacter character)
        {
            Console.WriteLine($"Character parse: {character.Name} (level {character.Level})");
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║        CHARACTER INFORMATION           ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");
            Console.WriteLine($"Name:         {character.Name}");
            Console.WriteLine($"Level:        {character.Level}");
            Console.WriteLine($"Souls:        {character.Souls}");
            Console.WriteLine($"Humanity:     {character.Humanity}");
            Console.WriteLine($"Gender:       {(character.IsMale ? "Male" : "Female")}");
            Console.WriteLine($"Class:        {character.GetClassName()}");
            Console.WriteLine();
            Console.WriteLine("═══ STATS ═══");
            Console.WriteLine($"Vitality:     {character.Vitality}");
            Console.WriteLine($"Attunement:   {character.Attunement}");
            Console.WriteLine($"Endurance:    {character.Endurance}");
            Console.WriteLine($"Strength:     {character.Strength}");
            Console.WriteLine($"Dexterity:    {character.Dexterity}");
            Console.WriteLine($"Resistance:   {character.Resistance}");
            Console.WriteLine($"Intelligence: {character.Intelligence}");
            Console.WriteLine($"Faith:        {character.Faith}");
            Console.WriteLine();
        }

        private static void PrintKnightsHonorProgress(byte[] normalizedCharacterData)
        {
            var readResult = DsrInventoryReader.ReadDetailed(normalizedCharacterData);
            IReadOnlyList<DsrInventoryEntry>? inventory = readResult.IsComplete ? readResult.Entries : null;
            var progress = KnightsHonorTracker.Evaluate(inventory);

            Console.WriteLine("═══ INVENTORY DIAGNOSTICS ═══");
            Console.WriteLine($"Inventory table: {FormatOffset(readResult.TableOffset)} ({readResult.Status})");
            Console.WriteLine($"Inventory completeness: {(readResult.IsComplete ? "COMPLETE" : "INCOMPLETE")}");
            Console.WriteLine($"Slots inspected: {readResult.InspectedSlotCount}/2048; occupied: {readResult.OccupiedSlotCount}; empty: {readResult.EmptySlotCount}; parsed entries: {readResult.Entries.Count}");
            Console.WriteLine("Categories: " + string.Join(", ", readResult.CategoryCounts.Select(pair => $"{pair.Key}={pair.Value}")));
            foreach (var entry in readResult.Entries)
                Console.WriteLine($"Entry: id={entry.ItemId} type=0x{entry.RawType:X8} category={entry.Category} quantity={entry.Quantity}");

            Console.WriteLine("═══ KNIGHT'S HONOR ═══");
            Console.WriteLine($"Tracker input: {(inventory is null ? "UNAVAILABLE (incomplete or invalid inventory)" : $"{inventory.Count} entries")}");
            Console.WriteLine($"Progress: {progress.CollectedCount}/{progress.TotalCount} ({progress.Percentage:F1}% confirmed)");
            Console.WriteLine($"Collected: {progress.CollectedCount}  Missing: {progress.MissingCount}  Unknown: {progress.UnknownCount}");
            foreach (var result in progress.Requirements)
                Console.WriteLine($"{result.State,-9} {result.Requirement.Name} [{string.Join(", ", result.MatchingItemIds)}]");
        }

        private static string FormatOffset(int offset) => $"0x{offset:X} ({offset})";

        private static string? FindSaveFile()
        {
            string dsrBasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NBGI", "DARK SOULS REMASTERED");
            if (!Directory.Exists(dsrBasePath)) return null;
            return Directory.GetDirectories(dsrBasePath)
                .SelectMany(folder => Directory.GetFiles(folder)
                    .Where(path => Path.GetExtension(path).Equals(".sl2", StringComparison.OrdinalIgnoreCase) ||
                                   Path.GetExtension(path).Equals(".co2", StringComparison.OrdinalIgnoreCase)))
                .Select(path => new FileInfo(path))
                .Where(file => file.Exists)
                .OrderByDescending(file => file.LastWriteTime)
                .Select(file => file.FullName)
                .FirstOrDefault();
        }

        private static bool IsUserDataEntryName(string name) =>
            name.Length == 12 && name.StartsWith("USER_DATA", StringComparison.Ordinal) &&
            name.AsSpan(9).IndexOfAnyExceptInRange('0', '9') < 0;
    }
}
