using GaneshFestivalAPI.DTOs.Mandals;
using Microsoft.AspNetCore.Http;

namespace GaneshFestivalAPI.Services.Interfaces;

public interface IMandalService
{
    Task<MandalResponse> CreateMandalAsync(MandalCreateRequest request, IFormFile[] images);
    Task<MandalResponse?> GetMandalByIdAsync(int id);
    Task<MandalResponse> UpdateMandalAsync(int id, MandalUpdateRequest request);
    Task<bool> DeleteMandalAsync(int id);
    Task<string[]> AddImagesToMandalAsync(int id, IFormFile[] images);
    Task<bool> DeleteMandalImageAsync(int mandalId, int imageId);
    Task<(List<MandalResponse> Mandals, int TotalCount)> GetMandalsAsync(string? search, string? area, int page, int pageSize);
    Task<(List<MandalResponse> Mandals, int TotalCount)> GetAllHomeGaneshMandalsAsync(string? search, string? area, int page, int pageSize);
    Task<(List<MandalResponse> Mandals, int TotalCount)> GetAllMandalsAsync(string? search, string? area, int page, int pageSize);
} 