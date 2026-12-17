using SoulsAchievementsTracker.Services;
using SoulsAchievementsTracker.Models;

namespace SoulsAchievementsTracker
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string? saveFilePath = FindSaveFile();
            if (saveFilePath == null)
            {
                Console.WriteLine("No save files found!");
                Console.WriteLine("Make sure Dark Souls Remastered is installed and you have at least one character.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Found save file: {saveFilePath}\n");
            byte[] saveData = File.ReadAllBytes(saveFilePath);
            DsrSaveArchive bnd = DsrSaveArchive.Read(saveData);
            byte[] userData;
            try { userData = bnd.ReadEntry("USER_DATA001"); }
            catch (KeyNotFoundException)
            {
                Console.WriteLine("Character slot 1 is empty!");
                Console.ReadKey();
                return;
            }

            var character = new DSRCharacter(DsrUserData.DecryptAndNormalize(userData));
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
    }
}
