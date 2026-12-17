using SoulsAchievementsTracker.Services;
using SoulsAchievementsTracker.Models;

namespace SoulsAchievementsTracker
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            if (args.Length > 1 || (args.Length == 1 && !IsUserDataEntryName(args[0])))
            {
                Console.WriteLine("Usage: SoulsAchievementsTracker.Console [USER_DATA###]");
                return;
            }

            string? saveFilePath = FindSaveFile();
            if (saveFilePath == null)
            {
                Console.WriteLine("No save files found!");
                Console.WriteLine("Make sure Dark Souls Remastered is installed and you have at least one character.");
                Console.ReadKey();
                return;
            }

            string userDataName = args.Length == 1 ? args[0] : "USER_DATA000";
            Console.WriteLine($"Found save file: {saveFilePath} ({userDataName})\n");
            DsrSaveArchive bnd = DsrSaveArchive.Read(File.ReadAllBytes(saveFilePath));
            byte[] userData;
            try { userData = bnd.ReadEntry(userDataName); }
            catch (KeyNotFoundException)
            {
                Console.WriteLine($"{userDataName} was not found in the save file.");
                Console.ReadKey();
                return;
            }

            byte[] normalizedCharacterData = DsrUserData.DecryptAndNormalize(userData);
            var character = new DSRCharacter(normalizedCharacterData);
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
            PrintKnightsHonorProgress(normalizedCharacterData);
        }

        private static void PrintKnightsHonorProgress(byte[] normalizedCharacterData)
        {
            IReadOnlyList<DsrInventoryEntry>? inventory = DsrInventoryReader.TryRead(normalizedCharacterData, out var parsedInventory)
                ? parsedInventory
                : null;
            var progress = KnightsHonorTracker.Evaluate(inventory);

            Console.WriteLine("═══ KNIGHT'S HONOR ═══");
            Console.WriteLine($"Progress: {progress.CollectedCount}/{progress.TotalCount} ({progress.Percentage:F1}% confirmed)");
            Console.WriteLine($"Collected: {progress.CollectedCount}  Missing: {progress.MissingCount}  Unknown: {progress.UnknownCount}");
            foreach (var result in progress.Requirements)
                Console.WriteLine($"{result.State,-9} {result.Requirement.Name}");
        }

        private static string? FindSaveFile()
        {
            string dsrBasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NBGI", "DARK SOULS REMASTERED");
            if (!Directory.Exists(dsrBasePath)) return null;
            return Directory.GetDirectories(dsrBasePath)
                .SelectMany(folder => Directory.GetFiles(folder, "*.sl2"))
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
