using GaneshFestivalAPI.Helpers;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace GaneshFestivalAPI.Services.Implementations;

public class LocalFileStorage : IFileStorage
{
    private readonly string _uploadRoot;
    private readonly IWebHostEnvironment _environment;

    public LocalFileStorage(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _environment = environment;
        _uploadRoot = configuration["UploadRoot"] ?? "uploads";
        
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
        var slug = Slugifier.Slugify(mandalName);
        var mandalPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Mandals", slug);
        Directory.CreateDirectory(mandalPath);

        var savedPaths = new List<string>();

        foreach (var file in files)
        {
            if (!FileNameSanitizer.IsValidFileExtension(file.FileName) || 
                !FileNameSanitizer.IsValidFileSize(file.Length))
                continue;

            var uniqueFileName = FileNameSanitizer.GenerateUniqueFileName(file.FileName, mandalPath);
            var filePath = Path.Combine(mandalPath, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = Path.Combine("uploads", "Mandals", slug, uniqueFileName).Replace('\\', '/');
            savedPaths.Add(relativePath);
        }

        return savedPaths.ToArray();
    }

    public async Task<string[]> SaveAdvertisementImagesAsync(string advertisementName, IFormFile[] files)
    {
        var slug = Slugifier.Slugify(advertisementName);
        var advertisementPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Advertisements", slug);
        Directory.CreateDirectory(advertisementPath);

        var savedPaths = new List<string>();

        foreach (var file in files)
        {
            if (!FileNameSanitizer.IsValidFileExtension(file.FileName) || 
                !FileNameSanitizer.IsValidFileSize(file.Length))
                continue;

            var uniqueFileName = FileNameSanitizer.GenerateUniqueFileName(file.FileName, advertisementPath);
            var filePath = Path.Combine(advertisementPath, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = Path.Combine("uploads", "Advertisements", slug, uniqueFileName).Replace('\\', '/');
            savedPaths.Add(relativePath);
        }

        return savedPaths.ToArray();
    }

    public async Task RenameMandalFolderAsync(string oldName, string newName)
    {
        var oldSlug = Slugifier.Slugify(oldName);
        var newSlug = Slugifier.Slugify(newName);
        
        var oldPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Mandals", oldSlug);
        var newPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Mandals", newSlug);

        if (Directory.Exists(oldPath) && !Directory.Exists(newPath))
        {
            Directory.Move(oldPath, newPath);
        }

        await Task.CompletedTask;
    }

    public async Task RenameAdvertisementFolderAsync(string oldName, string newName)
    {
        var oldSlug = Slugifier.Slugify(oldName);
        var newSlug = Slugifier.Slugify(newName);
        
        var oldPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Advertisements", oldSlug);
        var newPath = Path.Combine(_environment.ContentRootPath, _uploadRoot, "Advertisements", newSlug);

        if (Directory.Exists(oldPath) && !Directory.Exists(newPath))
        {
            Directory.Move(oldPath, newPath);
        }

        await Task.CompletedTask;
    }

    public async Task DeleteImageAsync(string relativePath)
    {
        var fullPath = Path.Combine(_environment.ContentRootPath, relativePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        await Task.CompletedTask;
    }

    public async Task DeleteFolderAsync(string relativeFolderPath)
    {
        var fullPath = Path.Combine(_environment.ContentRootPath, relativeFolderPath);
        if (Directory.Exists(fullPath))
        {
            Directory.Delete(fullPath, true);
        }

        await Task.CompletedTask;
    }
} 