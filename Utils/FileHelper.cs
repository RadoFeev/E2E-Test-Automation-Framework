namespace SeleniumAutomationFramework.Utils;

public static class FileHelper
{
    public static string EnsureDirectory(string rootPath, params string[] segments)
    {
        var allSegments = new List<string> { rootPath };
        allSegments.AddRange(segments);

        var fullPath = Path.Combine(allSegments.ToArray());
        Directory.CreateDirectory(fullPath);
        return fullPath;
    }
}
