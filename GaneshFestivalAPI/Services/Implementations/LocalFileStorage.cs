using GaneshFestivalAPI.Helpers;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace GaneshFestivalAPI.Services.Implementations;

public class LocalFileStorage : IFileStorage
{
    private readonly string _uploadRoot;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<LocalFileStorage> _logger;
    private readonly string _baseUrl;

    public LocalFileStorage(IConfiguration configuration, IWebHostEnvironment environment, ILogger<LocalFileStorage> logger)
    {
        _environment = environment;
        _logger = logger;
        _uploadRoot = configuration["UploadRoot"] ?? "uploads";
        _baseUrl = configuration["BaseUrl"] ?? "https://localhost:7000"; // Default base URL
        
        // Ensure upload directories exist
        EnsureDirectoriesExist();
    }

    private void EnsureDirectoriesExist()
    {
        var mandalsPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Mandals");
        var advertisementsPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Advertisements");
        
        Directory.CreateDirectory(mandalsPath);
        Directory.CreateDirectory(advertisementsPath);
    }

    public async Task<string[]> SaveMandalImagesAsync(string mandalName, IFormFile[] files)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(mandalName))
                throw new ArgumentException("Mandal name cannot be null or empty", nameof(mandalName));

            if (files == null || !files.Any())
                throw new ArgumentException("Files cannot be null or empty", nameof(files));

            // Create folder using mandal name (sanitized for file system)
            var sanitizedFolderName = SanitizeFolderName(mandalName);
            var mandalPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Mandals", sanitizedFolderName);
            
            try
            {
                Directory.CreateDirectory(mandalPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create directory for mandal {MandalName} at path {Path}", mandalName, mandalPath);
                throw new InvalidOperationException($"Failed to create directory for mandal '{mandalName}'", ex);
            }

            var savedPaths = new List<string>();

            foreach (var file in files)
            {
                try
                {
                    if (!FileNameSanitizer.IsValidFileExtension(file.FileName))
                    {
                        _logger.LogWarning("Skipping file {FileName} - invalid extension for mandal {MandalName}", file.FileName, mandalName);
                        continue;
                    }

                    if (!FileNameSanitizer.IsValidFileSize(file.Length))
                    {
                        _logger.LogWarning("Skipping file {FileName} - file size {FileSize} exceeds limit for mandal {MandalName}", 
                            file.FileName, file.Length, mandalName);
                        continue;
                    }

                    var uniqueFileName = FileNameSanitizer.GenerateUniqueFileName(file.FileName, mandalPath);
                    var filePath = Path.Combine(mandalPath, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    // Return full URL instead of relative path
                    var fullUrl = $"{_baseUrl}/{_uploadRoot}/Mandals/{sanitizedFolderName}/{uniqueFileName}";
                    savedPaths.Add(fullUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to save file {FileName} for mandal {MandalName}", file.FileName, mandalName);
                    // Continue with other files instead of failing completely
                }
            }

            _logger.LogInformation("Successfully saved {SavedCount} out of {TotalCount} files for mandal {MandalName}", 
                savedPaths.Count, files.Length, mandalName);

            return savedPaths.ToArray();
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Argument validation error in SaveMandalImages: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in SaveMandalImages for mandal {MandalName}: {Message}", mandalName, ex.Message);
            throw new InvalidOperationException($"Failed to save images for mandal '{mandalName}' due to an unexpected error", ex);
        }
    }

    public async Task<string[]> SaveAdvertisementImagesAsync(string advertisementName, IFormFile[] files)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(advertisementName))
                throw new ArgumentException("Advertisement name cannot be null or empty", nameof(advertisementName));

            if (files == null || !files.Any())
                throw new ArgumentException("Files cannot be null or empty", nameof(files));

            // Create folder using advertisement name (sanitized for file system)
            var sanitizedFolderName = SanitizeFolderName(advertisementName);
            var advertisementPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Advertisements", sanitizedFolderName);
            
            try
            {
                Directory.CreateDirectory(advertisementPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create directory for advertisement {AdvertisementName} at path {Path}", advertisementName, advertisementPath);
                throw new InvalidOperationException($"Failed to create directory for advertisement '{advertisementName}'", ex);
            }

            var savedPaths = new List<string>();

            foreach (var file in files)
            {
                try
                {
                    if (!FileNameSanitizer.IsValidFileExtension(file.FileName))
                    {
                        _logger.LogWarning("Skipping file {FileName} - invalid extension for advertisement {AdvertisementName}", file.FileName, advertisementName);
                        continue;
                    }

                    if (!FileNameSanitizer.IsValidFileSize(file.Length))
                    {
                        _logger.LogWarning("Skipping file {FileName} - file size {FileSize} exceeds limit for advertisement {AdvertisementName}", 
                            file.FileName, file.Length, advertisementName);
                        continue;
                    }

                    var uniqueFileName = FileNameSanitizer.GenerateUniqueFileName(file.FileName, advertisementPath);
                    var filePath = Path.Combine(advertisementPath, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    // Return full URL instead of relative path
                    var fullUrl = $"{_baseUrl}/{_uploadRoot}/Advertisements/{sanitizedFolderName}/{uniqueFileName}";
                    savedPaths.Add(fullUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to save file {FileName} for advertisement {AdvertisementName}", file.FileName, advertisementName);
                    // Continue with other files instead of failing completely
                }
            }

            _logger.LogInformation("Successfully saved {SavedCount} out of {TotalCount} files for advertisement {AdvertisementName}", 
                savedPaths.Count, files.Length, advertisementName);

            return savedPaths.ToArray();
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Argument validation error in SaveAdvertisementImages: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in SaveAdvertisementImages for advertisement {AdvertisementName}: {Message}", advertisementName, ex.Message);
            throw new InvalidOperationException($"Failed to save images for advertisement '{advertisementName}' due to an unexpected error", ex);
        }
    }

    public async Task RenameMandalFolderAsync(string oldName, string newName)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(oldName))
                throw new ArgumentException("Old name cannot be null or empty", nameof(oldName));

            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("New name cannot be null or empty", nameof(newName));

            var oldSanitizedFolderName = SanitizeFolderName(oldName);
            var newSanitizedFolderName = SanitizeFolderName(newName);
            
            var oldPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Mandals", oldSanitizedFolderName);
            var newPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Mandals", newSanitizedFolderName);

            if (Directory.Exists(oldPath) && !Directory.Exists(newPath))
            {
                try
                {
                    Directory.Move(oldPath, newPath);
                    _logger.LogInformation("Successfully renamed mandal folder from {OldName} to {NewName}", oldName, newName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to rename mandal folder from {OldName} to {NewName}", oldName, newName);
                    throw new InvalidOperationException($"Failed to rename mandal folder from '{oldName}' to '{newName}'", ex);
                }
            }
            else
            {
                _logger.LogInformation("Mandal folder rename not needed - old path exists: {OldPathExists}, new path exists: {NewPathExists}", 
                    Directory.Exists(oldPath), Directory.Exists(newPath));
            }

            await Task.CompletedTask;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Argument validation error in RenameMandalFolder: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in RenameMandalFolder from {OldName} to {NewName}: {Message}", oldName, newName, ex.Message);
            throw new InvalidOperationException($"Failed to rename mandal folder from '{oldName}' to '{newName}' due to an unexpected error", ex);
        }
    }

    public async Task RenameAdvertisementFolderAsync(string oldName, string newName)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(oldName))
                throw new ArgumentException("Old name cannot be null or empty", nameof(oldName));

            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("New name cannot be null or empty", nameof(newName));

            var oldSanitizedFolderName = SanitizeFolderName(oldName);
            var newSanitizedFolderName = SanitizeFolderName(newName);
            
            var oldPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Advertisements", oldSanitizedFolderName);
            var newPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Advertisements", newSanitizedFolderName);

            if (Directory.Exists(oldPath) && !Directory.Exists(newPath))
            {
                try
                {
                    Directory.Move(oldPath, newPath);
                    _logger.LogInformation("Successfully renamed advertisement folder from {OldName} to {NewName}", oldName, newName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to rename advertisement folder from {OldName} to {NewName}", oldName, newName);
                    throw new InvalidOperationException($"Failed to rename advertisement folder from '{oldName}' to '{newName}'", ex);
                }
            }
            else
            {
                _logger.LogInformation("Advertisement folder rename not needed - old path exists: {OldPathExists}, new path exists: {NewPathExists}", 
                    Directory.Exists(oldPath), Directory.Exists(newPath));
            }

            await Task.CompletedTask;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Argument validation error in RenameAdvertisementFolder: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in RenameAdvertisementFolder from {OldName} to {NewName}: {Message}", oldName, newName, ex.Message);
            throw new InvalidOperationException($"Failed to rename advertisement folder from '{oldName}' to '{newName}' due to an unexpected error", ex);
        }
    }

    public async Task DeleteImageAsync(string imageUrl)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                throw new ArgumentException("Image URL cannot be null or empty", nameof(imageUrl));

            // Extract relative path from full URL
            var relativePath = ExtractRelativePathFromUrl(imageUrl);
            if (string.IsNullOrEmpty(relativePath))
            {
                _logger.LogWarning("Could not extract relative path from URL: {ImageUrl}", imageUrl);
                return;
            }

            var fullPath = Path.Combine(_environment.ContentRootPath, relativePath);
            
            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                    _logger.LogInformation("Successfully deleted image at path: {RelativePath}", relativePath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to delete image at path: {RelativePath}", relativePath);
                    throw new InvalidOperationException($"Failed to delete image at path '{relativePath}'", ex);
                }
            }
            else
            {
                _logger.LogWarning("Image file not found at path: {RelativePath}", relativePath);
            }

            await Task.CompletedTask;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Argument validation error in DeleteImage: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in DeleteImage for URL {ImageUrl}: {Message}", imageUrl, ex.Message);
            throw new InvalidOperationException($"Failed to delete image at URL '{imageUrl}' due to an unexpected error", ex);
        }
    }

    public async Task DeleteFolderAsync(string folderPath)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Folder path cannot be null or empty", nameof(folderPath));

            var fullPath = Path.Combine(_environment.ContentRootPath, folderPath);
            
            if (Directory.Exists(fullPath))
            {
                try
                {
                    Directory.Delete(fullPath, true);
                    _logger.LogInformation("Successfully deleted folder at path: {FolderPath}", folderPath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to delete folder at path: {FolderPath}", folderPath);
                    throw new InvalidOperationException($"Failed to delete folder at path '{folderPath}'", ex);
                }
            }
            else
            {
                _logger.LogWarning("Folder not found at path: {FolderPath}", folderPath);
            }

            await Task.CompletedTask;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Argument validation error in DeleteFolder: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in DeleteFolder for path {FolderPath}: {Message}", folderPath, ex.Message);
            throw new InvalidOperationException($"Failed to delete folder at path '{folderPath}' due to an unexpected error", ex);
        }
    }

    /// <summary>
    /// Sanitizes folder name for file system compatibility
    /// </summary>
    private string SanitizeFolderName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "unnamed";

        // Remove or replace invalid characters for folder names
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = name;
        
        foreach (var invalidChar in invalidChars)
        {
            sanitized = sanitized.Replace(invalidChar, '_');
        }

        // Replace spaces with underscores
        sanitized = sanitized.Replace(' ', '_');
        
        // Limit length to avoid path too long issues
        if (sanitized.Length > 100)
        {
            sanitized = sanitized.Substring(0, 100);
        }

        return sanitized.Trim('_');
    }

    /// <summary>
    /// Extracts relative path from full URL
    /// </summary>
    private string? ExtractRelativePathFromUrl(string imageUrl)
    {
        try
        {
            if (Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri))
            {
                var path = uri.AbsolutePath;
                // Remove leading slash
                if (path.StartsWith("/"))
                    path = path.Substring(1);
                return path;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }
} 