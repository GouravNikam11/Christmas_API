using Microsoft.AspNetCore.Http;

namespace GaneshFestivalAPI.Services.Interfaces;

public interface IFileStorage
{
    Task<string[]> SaveMandalImagesAsync(string mandalName, IFormFile[] files);
    Task<string[]> SaveAdvertisementImagesAsync(string advertisementName, IFormFile[] files);
    Task RenameMandalFolderAsync(string oldName, string newName);
    Task RenameAdvertisementFolderAsync(string oldName, string newName);
    Task DeleteImageAsync(string relativePath);
    Task DeleteFolderAsync(string relativeFolderPath);
} 