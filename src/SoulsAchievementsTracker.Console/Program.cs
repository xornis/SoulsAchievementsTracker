using SoulsAchievementsTracker.Services;
using SoulsAchievementsTracker.Models;

namespace SoulsAchievementsTracker
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            if (!TryGetRequestedSlot(args, out var requestedSlot))
                return;

            while (RunPass(requestedSlot))
            {
                if (!WaitForNextPass())
                    return;
            }
        }

        private static bool RunPass(string? requestedSlot)
        {
            Console.WriteLine("══════════════════════════════════════════════════════════");
            var saveFiles = DiscoverSaveFiles();
            if (saveFiles.Count == 0)
            {
                Console.WriteLine("Save discovery: FAILED (no .sl2 or .co2 file found).");
                return true;
            }

            var saveFile = SelectSaveFile(saveFiles);
            if (saveFile is null)
                return false;

            var archive = ReadSaveArchive(saveFile);
            if (archive is null)
                return true;

            var discovery = DsrCharacterDiscovery.Discover(archive);
            Console.WriteLine($"Character discovery: {discovery.Characters.Count} occupied, {discovery.EmptySlotCount} empty, {discovery.Failures.Count} unreadable.");
            foreach (var failure in discovery.Failures)
                Console.WriteLine($"{failure.SlotName} read: FAILED ({failure.Message})");

            if (discovery.Characters.Count == 0)
            {
                Console.WriteLine("Character discovery: FAILED (no occupied character slots found).");
                return true;
            }
            Console.WriteLine("═════════════════════════════");

            var characterSlot = requestedSlot is null
                ? SelectCharacter(discovery.Characters)
                : DsrCharacterDiscovery.FindBySlot(discovery.Characters, requestedSlot);
            if (characterSlot is null)
            {
                if (requestedSlot is not null)
                    Console.WriteLine($"Character selection: FAILED ({requestedSlot} is missing, empty, or unreadable).");
                return requestedSlot is not null;
            }

            Console.WriteLine();
            Console.WriteLine("═══ CHARACTER READ DIAGNOSTICS ═══");
            Console.WriteLine($"{characterSlot.SlotName} read: SUCCESS ({characterSlot.EntrySize:N0} bytes)");
            Console.WriteLine($"Checksum/decryption/normalization: SUCCESS ({characterSlot.NormalizedData.Length:N0}-byte payload)");
            Console.WriteLine("══════════════════════════════════");
            Console.WriteLine();

            PrintCharacterInformation(new DSRCharacter(characterSlot.NormalizedData));
            PrintKnightsHonorProgress(characterSlot.NormalizedData);

            Console.WriteLine("══════════════════════════════════════════════════════════");
            return true;
        }

        private static bool WaitForNextPass()
        {
            Console.WriteLine("Press any key to check again...");
            if (Console.IsInputRedirected)
                return false;

            try
            {
                Console.ReadKey(intercept: true);
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
            catch (IOException)
            {
                return false;
            }
        }

        private static bool TryGetRequestedSlot(string[] args, out string? userDataName)
        {
            if (args.Length > 1 || (args.Length == 1 && !IsUserDataEntryName(args[0])))
            {
                Console.WriteLine("Usage: SoulsAchievementsTracker.Console [USER_DATA###]");
                userDataName = null;
                return false;
            }

            userDataName = args.Length == 1 ? args[0] : null;
            return true;
        }

        private static IReadOnlyList<DsrSaveFile> DiscoverSaveFiles()
        {
            var basePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NBGI", "DARK SOULS REMASTERED");
            return DsrSaveSelection.Discover(basePath);
        }

        private static DsrSaveFile? SelectSaveFile(IReadOnlyList<DsrSaveFile> saveFiles)
        {
            var formats = DsrSaveSelection.AvailableFormats(saveFiles);
            string format;
            if (formats.Count == 1)
            {
                format = formats[0];
            }
            else
            {
                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine("Select save format (type number):");
                    for (var i = 0; i < formats.Count; i++)
                        Console.WriteLine($"{i + 1}. DSR {formats[i]}");
                    Console.Write("Choice: ");
                    var input = Console.ReadLine();
                    if (input is null)
                        return null;
                    if (int.TryParse(input, out var choice) && choice >= 1 && choice <= formats.Count)
                    {
                        format = formats[choice - 1];
                        break;
                    }
                    Console.WriteLine("Save selection: FAILED (invalid format selection).");
                }
            }

            return DsrSaveSelection.SelectNewest(saveFiles, format);
        }

        private static DsrSaveArchive? ReadSaveArchive(DsrSaveFile saveFile)
        {
            var saveFilePath = saveFile.Path;
            var fileInfo = new FileInfo(saveFilePath);
            Console.WriteLine();
            Console.WriteLine("═══ SAVE READ DIAGNOSTICS ═══");
            Console.WriteLine($"Save discovery: SUCCESS");
            Console.WriteLine($"Path: {fileInfo.FullName}");
            Console.WriteLine($"Format: DSR {fileInfo.Extension.ToLowerInvariant()} / BND4 reader");
            Console.WriteLine($"Metadata: {fileInfo.Length:N0} bytes; modified {fileInfo.LastWriteTime:O}");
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

            try
            {
                var bnd = DsrSaveArchive.Read(saveData);
                Console.WriteLine($"BND4 parse: SUCCESS ({bnd.EntryNames.Count} entries: {string.Join(", ", bnd.EntryNames)})");
                return bnd;
            }
            catch (InvalidDataException exception)
            {
                Console.WriteLine($"BND4 parse: FAILED ({exception.Message})");
                return null;
            }
        }

        private static DsrCharacterSlot? SelectCharacter(IReadOnlyList<DsrCharacterSlot> characters)
        {
            if (characters.Count == 1)
                return characters[0];

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Select character (type number):");
                for (var i = 0; i < characters.Count; i++)
                    Console.WriteLine($"{i + 1}. {characters[i].SlotName} — {characters[i].Name} (level {characters[i].Level})");

                Console.Write("Choice: ");
                var input = Console.ReadLine();
                if (input is null)
                    return null;
                if (int.TryParse(input, out var choice) && choice >= 1 && choice <= characters.Count)
                    return characters[choice - 1];
                Console.WriteLine("Character selection: FAILED (invalid selection).");
            }
        }

        private static void PrintCharacterInformation(DSRCharacter character)
        {
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║        CHARACTER INFORMATION           ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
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
            Console.WriteLine("═════════════");
        }

        private static void PrintKnightsHonorProgress(byte[] normalizedCharacterData)
        {
            var readResult = DsrInventoryReader.ReadDetailed(normalizedCharacterData);
            IReadOnlyList<DsrInventoryEntry>? inventory = readResult.IsComplete ? readResult.Entries : null;
            var progress = KnightsHonorTracker.Evaluate(inventory);

            Console.WriteLine();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║        INVENTORY INFORMATION           ║");
            Console.WriteLine("╚════════════════════════════════════════╝");

            Console.WriteLine();
            Console.WriteLine("═══ INVENTORY DIAGNOSTICS ═══");
            Console.WriteLine($"Inventory table: {FormatOffset(readResult.TableOffset)} ({readResult.Status})");
            Console.WriteLine($"Inventory completeness: {(readResult.IsComplete ? "COMPLETE" : "INCOMPLETE")}");
            Console.WriteLine($"Slots inspected: {readResult.InspectedSlotCount}/2048; occupied: {readResult.OccupiedSlotCount}; empty: {readResult.EmptySlotCount}; parsed entries: {readResult.Entries.Count}");
            Console.WriteLine("Categories: " + string.Join(", ", readResult.CategoryCounts.Select(pair => $"{pair.Key}={pair.Value}")));
            foreach (var entry in readResult.Entries)
                Console.WriteLine($"Entry: id={entry.ItemId} type=0x{entry.RawType:X8} category={entry.Category} quantity={entry.Quantity}");
            Console.WriteLine("═════════════════════════════");

            Console.WriteLine();
            Console.WriteLine("═══ KNIGHT'S HONOR ═══");
            Console.WriteLine($"Tracker input: {(inventory is null ? "UNAVAILABLE (incomplete or invalid inventory)" : $"{inventory.Count} entries")}");
            Console.WriteLine($"Progress: {progress.CollectedCount}/{progress.TotalCount} ({progress.Percentage:F1}% confirmed)");
            Console.WriteLine($"Collected: {progress.CollectedCount}  Missing: {progress.MissingCount}  Unknown: {progress.UnknownCount}");
            foreach (var result in progress.Requirements)
                Console.WriteLine($"{result.State,-9} {result.Requirement.Name} [{string.Join(", ", result.MatchingItemIds)}]");
            Console.WriteLine("══════════════════════");
            Console.WriteLine();
        }

        private static string FormatOffset(int offset) => $"0x{offset:X} ({offset})";

        private static bool IsUserDataEntryName(string name) =>
            name.Length == 12 && name.StartsWith("USER_DATA", StringComparison.Ordinal) &&
            name.AsSpan(9).IndexOfAnyExceptInRange('0', '9') < 0;
    }
}
