using GaneshFestivalAPI.DTOs.Advertisements;
using Microsoft.AspNetCore.Http;

namespace GaneshFestivalAPI.Services.Interfaces;

public interface IAdvertisementService
{
    Task<AdvertisementResponse> CreateAdvertisementAsync(AdvertisementCreateRequest request, IFormFile[] images, int advertiserId);
    Task<AdvertisementResponse?> GetAdvertisementByIdAsync(int id, int advertiserId);
    Task<AdvertisementResponse> UpdateAdvertisementAsync(int id, AdvertisementUpdateRequest request, int advertiserId);
    Task<bool> DeleteAdvertisementAsync(int id, int advertiserId);
    Task<string[]> AddImagesToAdvertisementAsync(int id, IFormFile[] images, int advertiserId);
    Task<bool> DeleteAdvertisementImageAsync(int advertisementId, int imageId, int advertiserId);
    Task<(List<AdvertisementResponse> Advertisements, int TotalCount)> GetAdvertisementsAsync(int advertiserId, int page, int pageSize);
    Task<List<string>> GetTopAdvertisementImagesAsync();


    Task<List<object>> GetAllAdvertisementsWithImagesAsync();
} 