using AutoMapper;
using GaneshFestivalAPI.Data;
using GaneshFestivalAPI.DTOs.Advertisements;
using GaneshFestivalAPI.Entities;
using GaneshFestivalAPI.Helpers;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace GaneshFestivalAPI.Services.Implementations;

public class AdvertisementService : IAdvertisementService
{
    private readonly AppDbContext _context;
    private readonly IFileStorage _fileStorage;
    private readonly IMapper _mapper;

    public AdvertisementService(AppDbContext context, IFileStorage fileStorage, IMapper mapper)
    {
        _context = context;
        _fileStorage = fileStorage;
        _mapper = mapper;
    }

    public async Task<AdvertisementResponse> CreateAdvertisementAsync(AdvertisementCreateRequest request, IFormFile[] images, int advertiserId)
    {
        var slug = Slugifier.Slugify(request.AdvertisementName);
        
        // Check if slug already exists
        var existingAdvertisement = await _context.Advertisements.FirstOrDefaultAsync(a => a.Slug == slug);
        if (existingAdvertisement != null)
        {
            // Add a number suffix to make it unique
            var counter = 1;
            while (await _context.Advertisements.AnyAsync(a => a.Slug == $"{slug}-{counter}"))
                counter++;
            slug = $"{slug}-{counter}";
        }

        var advertisement = new Advertisement
        {
            AdvertiserId = advertiserId,
            AdvertisementName = request.AdvertisementName,
            Address = request.Address,
            Slug = slug,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Advertisements.Add(advertisement);
        await _context.SaveChangesAsync();

        // Save images
        if (images != null && images.Length > 0)
        {
            var imagePaths = await _fileStorage.SaveAdvertisementImagesAsync(request.AdvertisementName, images);
            
            foreach (var imagePath in imagePaths)
            {
                var advertisementImage = new AdvertisementImage
                {
                    AdvertisementId = advertisement.AdvertisementId,
                    ImagePath = imagePath,
                    CreatedAt = DateTime.UtcNow
                };
                _context.AdvertisementImages.Add(advertisementImage);
            }
        }

        await _context.SaveChangesAsync();

        return await GetAdvertisementByIdAsync(advertisement.AdvertisementId, advertiserId) ?? throw new InvalidOperationException("Failed to create advertisement");
    }

    public async Task<AdvertisementResponse?> GetAdvertisementByIdAsync(int id, int advertiserId)
    {
        var advertisement = await _context.Advertisements
            .Include(a => a.Images)
            .FirstOrDefaultAsync(a => a.AdvertisementId == id && a.AdvertiserId == advertiserId);

        if (advertisement == null)
            return null;

        return _mapper.Map<AdvertisementResponse>(advertisement);
    }

    public async Task<AdvertisementResponse> UpdateAdvertisementAsync(int id, AdvertisementUpdateRequest request, int advertiserId)
    {
        var advertisement = await _context.Advertisements.FirstOrDefaultAsync(a => a.AdvertisementId == id && a.AdvertiserId == advertiserId);
        if (advertisement == null)
            throw new InvalidOperationException("Advertisement not found");

        var oldName = advertisement.AdvertisementName;
        var nameChanged = false;

        if (!string.IsNullOrEmpty(request.AdvertisementName) && request.AdvertisementName != advertisement.AdvertisementName)
        {
            advertisement.AdvertisementName = request.AdvertisementName;
            var newSlug = Slugifier.Slugify(request.AdvertisementName);
            
            // Check if new slug already exists
            var existingAdvertisement = await _context.Advertisements.FirstOrDefaultAsync(a => a.Slug == newSlug && a.AdvertisementId != id);
            if (existingAdvertisement != null)
            {
                var counter = 1;
                while (await _context.Advertisements.AnyAsync(a => a.Slug == $"{newSlug}-{counter}" && a.AdvertisementId != id))
                    counter++;
                newSlug = $"{newSlug}-{counter}";
            }
            
            advertisement.Slug = newSlug;
            nameChanged = true;
        }

        if (!string.IsNullOrEmpty(request.Address))
            advertisement.Address = request.Address;

        advertisement.UpdatedAt = DateTime.UtcNow;

        // If name changed, rename folder and update image paths
        if (nameChanged)
        {
            await _fileStorage.RenameAdvertisementFolderAsync(oldName, advertisement.AdvertisementName);
            
            // Update image paths in database
            var images = await _context.AdvertisementImages.Where(i => i.AdvertisementId == id).ToListAsync();
            foreach (var image in images)
            {
                var oldPath = image.ImagePath;
                var newPath = oldPath.Replace($"uploads/Advertisements/{Slugifier.Slugify(oldName)}", $"uploads/Advertisements/{advertisement.Slug}");
                image.ImagePath = newPath;
            }
        }

        await _context.SaveChangesAsync();

        return await GetAdvertisementByIdAsync(id, advertiserId) ?? throw new InvalidOperationException("Failed to update advertisement");
    }

    public async Task<bool> DeleteAdvertisementAsync(int id, int advertiserId)
    {
        var advertisement = await _context.Advertisements.FirstOrDefaultAsync(a => a.AdvertisementId == id && a.AdvertiserId == advertiserId);
        if (advertisement == null)
            return false;

        // Delete folder
        await _fileStorage.DeleteFolderAsync($"uploads/Advertisements/{advertisement.Slug}");

        // Delete from database (cascade will handle related records)
        _context.Advertisements.Remove(advertisement);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<string[]> AddImagesToAdvertisementAsync(int id, IFormFile[] images, int advertiserId)
    {
        var advertisement = await _context.Advertisements.FirstOrDefaultAsync(a => a.AdvertisementId == id && a.AdvertiserId == advertiserId);
        if (advertisement == null)
            throw new InvalidOperationException("Advertisement not found");

        var imagePaths = await _fileStorage.SaveAdvertisementImagesAsync(advertisement.AdvertisementName, images);
        
        foreach (var imagePath in imagePaths)
        {
            var advertisementImage = new AdvertisementImage
            {
                AdvertisementId = id,
                ImagePath = imagePath,
                CreatedAt = DateTime.UtcNow
            };
            _context.AdvertisementImages.Add(advertisementImage);
        }

        await _context.SaveChangesAsync();
        return imagePaths;
    }

    public async Task<bool> DeleteAdvertisementImageAsync(int advertisementId, int imageId, int advertiserId)
    {
        var image = await _context.AdvertisementImages
            .Include(i => i.Advertisement)
            .FirstOrDefaultAsync(i => i.AdvertisementImageId == imageId && i.AdvertisementId == advertisementId && i.Advertisement.AdvertiserId == advertiserId);
        
        if (image == null)
            return false;

        // Delete physical file
        await _fileStorage.DeleteImageAsync(image.ImagePath);

        // Delete from database
        _context.AdvertisementImages.Remove(image);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<(List<AdvertisementResponse> Advertisements, int TotalCount)> GetAdvertisementsAsync(int advertiserId, int page, int pageSize)
    {
        var query = _context.Advertisements.Where(a => a.AdvertiserId == advertiserId);

        var totalCount = await query.CountAsync();

        var advertisements = await query
            .Include(a => a.Images)
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var responses = advertisements.Select(a => _mapper.Map<AdvertisementResponse>(a)).ToList();

        return (responses, totalCount);
    }

    public async Task<List<string>> GetTopAdvertisementImagesAsync()
    {
        var advertisements = await _context.Advertisements
            .Include(a => a.Images)
            .OrderByDescending(a => a.CreatedAt)
            .Take(10)
            .ToListAsync();

        var imagePaths = new List<string>();
        foreach (var advertisement in advertisements)
        {
            if (advertisement.Images.Any())
            {
                imagePaths.Add(advertisement.Images.First().ImagePath);
            }
        }

        return imagePaths;
    }

    public async Task<List<object>> GetAllAdvertisementsWithImagesAsync()
    {
        try
        {
            // Fetch all advertisements with their images
            var advertisements = await _context.Advertisements
                .Include(a => a.Images)
                .ToListAsync();

            // Create the result list
            var result = advertisements.Select(a => new
            {
                id = a.AdvertisementId,
                name = a.AdvertisementName,
                address = a.Address,
                images = a.Images.Select(img => img.ImagePath).ToArray()
            }).ToList<object>();

            // Shuffle the result in memory for random order
            var random = new Random();
            var shuffledResult = result.OrderBy(x => random.Next()).ToList();

            return shuffledResult;
        }
        catch (Exception ex)
        {
            // Log the error (you can inject ILogger if needed)
            // _logger.LogError(ex, "Error occurred while retrieving advertisements with images: {Message}", ex.Message);
            throw new InvalidOperationException($"Failed to retrieve advertisements with images: {ex.Message}", ex);
        }
    }
} 