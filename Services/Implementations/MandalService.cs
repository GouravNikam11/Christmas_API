using AutoMapper;
using GaneshFestivalAPI.Data;
using GaneshFestivalAPI.DTOs.Mandals;
using GaneshFestivalAPI.Entities;
using GaneshFestivalAPI.Helpers;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace GaneshFestivalAPI.Services.Implementations;

public class MandalService : IMandalService
{
    private readonly AppDbContext _context;
    private readonly IFileStorage _fileStorage;
    private readonly IMapper _mapper;

    public MandalService(AppDbContext context, IFileStorage fileStorage, IMapper mapper)
    {
        _context = context;
        _fileStorage = fileStorage;
        _mapper = mapper;
    }

    public async Task<MandalResponse> CreateMandalAsync(MandalCreateRequest request, IFormFile[] images)
    {
        var slug = Slugifier.Slugify(request.MandalName);
        
        // Check if slug already exists
        var existingMandal = await _context.Mandals.FirstOrDefaultAsync(m => m.Slug == slug);
        if (existingMandal != null)
        {
            // Add a number suffix to make it unique
            var counter = 1;
            while (await _context.Mandals.AnyAsync(m => m.Slug == $"{slug}-{counter}"))
                counter++;
            slug = $"{slug}-{counter}";
        }

        var mandal = new Mandal
        {
            MandalName = request.MandalName,
            Area = request.Area,
            Address = request.Address,
            Description = request.Description,
            Slug = slug,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Mandals.Add(mandal);
        await _context.SaveChangesAsync();

        // Save images
        if (images != null && images.Length > 0)
        {
            var imagePaths = await _fileStorage.SaveMandalImagesAsync(request.MandalName, images);
            
            foreach (var imagePath in imagePaths)
            {
                var mandalImage = new MandalImage
                {
                    MandalId = mandal.MandalId,
                    ImagePath = imagePath,
                    CreatedAt = DateTime.UtcNow
                };
                _context.MandalImages.Add(mandalImage);
            }
        }

        // Add events
        if (request.Events != null)
        {
            foreach (var eventRequest in request.Events)
            {
                var mandalEvent = new MandalEvent
                {
                    MandalId = mandal.MandalId,
                    EventName = eventRequest.EventName,
                    EventDate = eventRequest.EventDate,
                    EventDescription = eventRequest.EventDescription,
                    CreatedAt = DateTime.UtcNow
                };
                _context.MandalEvents.Add(mandalEvent);
            }
        }

        await _context.SaveChangesAsync();

        return await GetMandalByIdAsync(mandal.MandalId) ?? throw new InvalidOperationException("Failed to create mandal");
    }

    public async Task<MandalResponse?> GetMandalByIdAsync(int id)
    {
        var mandal = await _context.Mandals
            .Include(m => m.Images)
            .Include(m => m.Events)
            .FirstOrDefaultAsync(m => m.MandalId == id);

        if (mandal == null)
            return null;

        var likeCount = await _context.MandalLikes.CountAsync(l => l.MandalId == id);
        var viewCount = await _context.MandalViews.CountAsync(v => v.MandalId == id);

        var response = _mapper.Map<MandalResponse>(mandal);
        response.LikeCount = likeCount;
        response.ViewCount = viewCount;

        return response;
    }

    public async Task<MandalResponse> UpdateMandalAsync(int id, MandalUpdateRequest request)
    {
        var mandal = await _context.Mandals.FirstOrDefaultAsync(m => m.MandalId == id);
        if (mandal == null)
            throw new InvalidOperationException("Mandal not found");

        var oldName = mandal.MandalName;
        var nameChanged = false;

        if (!string.IsNullOrEmpty(request.MandalName) && request.MandalName != mandal.MandalName)
        {
            mandal.MandalName = request.MandalName;
            var newSlug = Slugifier.Slugify(request.MandalName);
            
            // Check if new slug already exists
            var existingMandal = await _context.Mandals.FirstOrDefaultAsync(m => m.Slug == newSlug && m.MandalId != id);
            if (existingMandal != null)
            {
                var counter = 1;
                while (await _context.Mandals.AnyAsync(m => m.Slug == $"{newSlug}-{counter}" && m.MandalId != id))
                    counter++;
                newSlug = $"{newSlug}-{counter}";
            }
            
            mandal.Slug = newSlug;
            nameChanged = true;
        }

        if (!string.IsNullOrEmpty(request.Area))
            mandal.Area = request.Area;

        if (!string.IsNullOrEmpty(request.Address))
            mandal.Address = request.Address;

        if (!string.IsNullOrEmpty(request.Description))
            mandal.Description = request.Description;

        mandal.UpdatedAt = DateTime.UtcNow;

        // If name changed, rename folder and update image paths
        if (nameChanged)
        {
            await _fileStorage.RenameMandalFolderAsync(oldName, mandal.MandalName);
            
            // Update image paths in database
            var images = await _context.MandalImages.Where(i => i.MandalId == id).ToListAsync();
            foreach (var image in images)
            {
                var oldPath = image.ImagePath;
                var newPath = oldPath.Replace($"uploads/Mandals/{Slugifier.Slugify(oldName)}", $"uploads/Mandals/{mandal.Slug}");
                image.ImagePath = newPath;
            }
        }

        await _context.SaveChangesAsync();

        return await GetMandalByIdAsync(id) ?? throw new InvalidOperationException("Failed to update mandal");
    }

    public async Task<bool> DeleteMandalAsync(int id)
    {
        var mandal = await _context.Mandals.FirstOrDefaultAsync(m => m.MandalId == id);
        if (mandal == null)
            return false;

        // Delete folder
        await _fileStorage.DeleteFolderAsync($"uploads/Mandals/{mandal.Slug}");

        // Delete from database (cascade will handle related records)
        _context.Mandals.Remove(mandal);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<string[]> AddImagesToMandalAsync(int id, IFormFile[] images)
    {
        var mandal = await _context.Mandals.FirstOrDefaultAsync(m => m.MandalId == id);
        if (mandal == null)
            throw new InvalidOperationException("Mandal not found");

        var imagePaths = await _fileStorage.SaveMandalImagesAsync(mandal.MandalName, images);
        
        foreach (var imagePath in imagePaths)
        {
            var mandalImage = new MandalImage
            {
                MandalId = id,
                ImagePath = imagePath,
                CreatedAt = DateTime.UtcNow
            };
            _context.MandalImages.Add(mandalImage);
        }

        await _context.SaveChangesAsync();
        return imagePaths;
    }

    public async Task<bool> DeleteMandalImageAsync(int mandalId, int imageId)
    {
        var image = await _context.MandalImages
            .FirstOrDefaultAsync(i => i.MandalImageId == imageId && i.MandalId == mandalId);
        
        if (image == null)
            return false;

        // Delete physical file
        await _fileStorage.DeleteImageAsync(image.ImagePath);

        // Delete from database
        _context.MandalImages.Remove(image);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<(List<MandalResponse> Mandals, int TotalCount)> GetMandalsAsync(string? search, string? area, int page, int pageSize)
    {
        var query = _context.Mandals.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(m => m.MandalName.Contains(search) || m.Description.Contains(search));
        }

        if (!string.IsNullOrEmpty(area))
        {
            query = query.Where(m => m.Area.Contains(area));
        }

        var totalCount = await query.CountAsync();

        var mandals = await query
            .Include(m => m.Images)
            .OrderByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var responses = new List<MandalResponse>();
        foreach (var mandal in mandals)
        {
            var likeCount = await _context.MandalLikes.CountAsync(l => l.MandalId == mandal.MandalId);
            var viewCount = await _context.MandalViews.CountAsync(v => v.MandalId == mandal.MandalId);

            var response = _mapper.Map<MandalResponse>(mandal);
            response.LikeCount = likeCount;
            response.ViewCount = viewCount;
            responses.Add(response);
        }

        return (responses, totalCount);
    }
} 