using System.Text.RegularExpressions;

namespace GaneshFestivalAPI.Helpers;

public static class FileNameSanitizer
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private static readonly long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    public static bool IsValidFileExtension(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return AllowedExtensions.Contains(extension);
    }

    public static bool IsValidFileSize(long fileSizeBytes)
    {
        return fileSizeBytes <= MaxFileSizeBytes;
    }

    public static string SanitizeFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return string.Empty;

        // Get the extension
        var extension = Path.GetExtension(fileName);
        var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);

        // Remove invalid characters
        var sanitized = Regex.Replace(nameWithoutExtension, @"[^a-zA-Z0-9\s\-_]", "");
        sanitized = Regex.Replace(sanitized, @"\s+", "_");
        sanitized = sanitized.Trim('_');

        // Ensure the name is not empty
        if (string.IsNullOrWhiteSpace(sanitized))
            sanitized = "file";

        return sanitized + extension;
    }

    public static string GenerateUniqueFileName(string originalFileName, string directoryPath)
    {
        var sanitizedFileName = SanitizeFileName(originalFileName);
        var nameWithoutExtension = Path.GetFileNameWithoutExtension(sanitizedFileName);
        var extension = Path.GetExtension(sanitizedFileName);
        var counter = 1;
        var uniqueFileName = sanitizedFileName;

        while (File.Exists(Path.Combine(directoryPath, uniqueFileName)))
        {
            uniqueFileName = $"{nameWithoutExtension}_{counter}{extension}";
            counter++;
        }

        return uniqueFileName;
    }
} 