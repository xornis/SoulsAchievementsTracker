namespace SoulsAchievementsTracker.Services;

public sealed record DsrSaveFile(string Path, string Format, DateTime LastWriteTime);

public static class DsrSaveSelection
{
    public static IReadOnlyList<DsrSaveFile> Discover(string basePath)
    {
        if (!Directory.Exists(basePath))
            return Array.Empty<DsrSaveFile>();

        return Directory.GetDirectories(basePath)
            .SelectMany(folder => Directory.GetFiles(folder))
            .Where(path => Path.GetExtension(path).Equals(".sl2", StringComparison.OrdinalIgnoreCase) ||
                           Path.GetExtension(path).Equals(".co2", StringComparison.OrdinalIgnoreCase))
            .Select(path => new FileInfo(path))
            .Where(file => file.Exists)
            .Select(file => new DsrSaveFile(file.FullName, file.Extension.ToLowerInvariant(), file.LastWriteTime))
            .ToArray();
    }

    public static IReadOnlyList<string> AvailableFormats(IEnumerable<DsrSaveFile> files) =>
        files.Select(file => file.Format).Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(format => format, StringComparer.OrdinalIgnoreCase).ToArray();

    public static DsrSaveFile? SelectNewest(IEnumerable<DsrSaveFile> files, string format) =>
        files.Where(file => file.Format.Equals(format, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(file => file.LastWriteTime).FirstOrDefault();
}
