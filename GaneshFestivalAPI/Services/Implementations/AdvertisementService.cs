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
    private readonly ILogger<AdvertisementService> _logger;

    public AdvertisementService(AppDbContext context, IFileStorage fileStorage, IMapper mapper, ILogger<AdvertisementService> logger)
    {
        _context = context;
        _fileStorage = fileStorage;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<AdvertisementResponse> CreateAdvertisementAsync(AdvertisementCreateRequest request, IFormFile[] images, int advertiserId)
    {
        try
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Advertisement creation request cannot be null");

            if (images == null)
                throw new ArgumentNullException(nameof(images), "Images cannot be null");

            if (advertiserId <= 0)
                throw new ArgumentException("Advertiser ID must be greater than 0", nameof(advertiserId));

            var advertisement = new Advertisement
            {
                AdvertisementName = request.AdvertisementName,
                Address = request.Address,
                AdvertiserId = advertiserId,
                CreatedDate = DateTime.UtcNow
            };

            _context.Advertisements.Add(advertisement);
            await _context.SaveChangesAsync();

            // Save images
            if (images.Any())
            {
                var imagePaths = await _fileStorage.SaveAdvertisementImagesAsync(request.AdvertisementName, images);
                
                foreach (var imagePath in imagePaths)
                {
                    var advertisementImage = new AdvertisementImage
                    {
                        AdvertisementId = advertisement.AdvertisementId,
                        ImagePath = imagePath,
                        UploadedDate = DateTime.UtcNow
                    };
                    _context.AdvertisementImages.Add(advertisementImage);
                }
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Advertisement created successfully: {AdvertisementName} with ID {AdvertisementId} for advertiser {AdvertiserId}", 
                request.AdvertisementName, advertisement.AdvertisementId, advertiserId);

            return await GetAdvertisementByIdAsync(advertisement.AdvertisementId, advertiserId) ?? 
                throw new InvalidOperationException("Failed to retrieve created advertisement");
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogError(ex, "Argument validation error in CreateAdvertisement: {Message}", ex.Message);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in CreateAdvertisement: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in CreateAdvertisement: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to create advertisement due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in CreateAdvertisement: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to create advertisement due to an unexpected error", ex);
        }
    }

    public async Task<AdvertisementResponse?> GetAdvertisementByIdAsync(int id, int advertiserId)
    {
        try
        {
            if (id <= 0)
                throw new ArgumentException("Advertisement ID must be greater than 0", nameof(id));

            if (advertiserId <= 0)
                throw new ArgumentException("Advertiser ID must be greater than 0", nameof(advertiserId));

            var advertisement = await _context.Advertisements
                .Include(a => a.Images)
                .Include(a => a.Advertiser)
                .FirstOrDefaultAsync(a => a.AdvertisementId == id && a.AdvertiserId == advertiserId);

            if (advertisement == null)
            {
                _logger.LogWarning("Advertisement not found with ID {AdvertisementId} for advertiser {AdvertiserId}", id, advertiserId);
                return null;
            }

            return _mapper.Map<AdvertisementResponse>(advertisement);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in GetAdvertisementById: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetAdvertisementById for ID {AdvertisementId}, advertiser {AdvertiserId}: {Message}", 
                id, advertiserId, ex.Message);
            throw new InvalidOperationException("Failed to retrieve advertisement due to an unexpected error", ex);
        }
    }

    public async Task<AdvertisementResponse> UpdateAdvertisementAsync(int id, AdvertisementUpdateRequest request, int advertiserId)
    {
        try
        {
            if (id <= 0)
                throw new ArgumentException("Advertisement ID must be greater than 0", nameof(id));

            if (request == null)
                throw new ArgumentNullException(nameof(request), "Update request cannot be null");

            if (advertiserId <= 0)
                throw new ArgumentException("Advertiser ID must be greater than 0", nameof(advertiserId));

            var advertisement = await _context.Advertisements
                .FirstOrDefaultAsync(a => a.AdvertisementId == id && a.AdvertiserId == advertiserId);
            
            if (advertisement == null)
                throw new InvalidOperationException($"Advertisement with ID {id} not found for advertiser {advertiserId}");

            var oldName = advertisement.AdvertisementName;
            var nameChanged = false;

            if (!string.IsNullOrEmpty(request.AdvertisementName) && request.AdvertisementName != advertisement.AdvertisementName)
            {
                advertisement.AdvertisementName = request.AdvertisementName;
                nameChanged = true;
            }

            if (!string.IsNullOrEmpty(request.Address))
                advertisement.Address = request.Address;

            // If name changed, rename folder and update image paths
            if (nameChanged)
            {
                await _fileStorage.RenameAdvertisementFolderAsync(oldName, advertisement.AdvertisementName);
                
                // Update image paths in database - extract old and new folder names
                var oldFolderName = SanitizeFolderName(oldName);
                var newFolderName = SanitizeFolderName(advertisement.AdvertisementName);
                
                var images = await _context.AdvertisementImages.Where(i => i.AdvertisementId == id).ToListAsync();
                foreach (var image in images)
                {
                    var oldPath = image.ImagePath;
                    var newPath = oldPath.Replace($"/Advertisements/{oldFolderName}/", $"/Advertisements/{newFolderName}/");
                    image.ImagePath = newPath;
                }
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Advertisement updated successfully: {AdvertisementName} with ID {AdvertisementId} for advertiser {AdvertiserId}", 
                advertisement.AdvertisementName, id, advertiserId);

            return await GetAdvertisementByIdAsync(id, advertiserId) ?? 
                throw new InvalidOperationException("Failed to retrieve updated advertisement");
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogError(ex, "Argument validation error in UpdateAdvertisement: {Message}", ex.Message);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in UpdateAdvertisement: {Message}", ex.Message);
            throw;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Business logic error in UpdateAdvertisement: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in UpdateAdvertisement: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to update advertisement due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in UpdateAdvertisement for ID {AdvertisementId}, advertiser {AdvertiserId}: {Message}", 
                id, advertiserId, ex.Message);
            throw new InvalidOperationException("Failed to update advertisement due to an unexpected error", ex);
        }
    }

    public async Task<bool> DeleteAdvertisementAsync(int id, int advertiserId)
    {
        try
        {
            if (id <= 0)
                throw new ArgumentException("Advertisement ID must be greater than 0", nameof(id));

            if (advertiserId <= 0)
                throw new ArgumentException("Advertiser ID must be greater than 0", nameof(advertiserId));

            var advertisement = await _context.Advertisements
                .FirstOrDefaultAsync(a => a.AdvertisementId == id && a.AdvertiserId == advertiserId);
            
            if (advertisement == null)
            {
                _logger.LogWarning("Attempt to delete non-existent advertisement with ID {AdvertisementId} for advertiser {AdvertiserId}", 
                    id, advertiserId);
                return false;
            }

            // Delete folder
            var folderName = SanitizeFolderName(advertisement.AdvertisementName);
            await _fileStorage.DeleteFolderAsync($"uploads/Advertisements/{folderName}");

            // Delete from database (cascade will handle related records)
            _context.Advertisements.Remove(advertisement);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Advertisement deleted successfully: {AdvertisementName} with ID {AdvertisementId} for advertiser {AdvertiserId}", 
                advertisement.AdvertisementName, id, advertiserId);

            return true;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in DeleteAdvertisement: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in DeleteAdvertisement: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to delete advertisement due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in DeleteAdvertisement for ID {AdvertisementId}, advertiser {AdvertiserId}: {Message}", 
                id, advertiserId, ex.Message);
            throw new InvalidOperationException("Failed to delete advertisement due to an unexpected error", ex);
        }
    }

    public async Task<string[]> AddImagesToAdvertisementAsync(int id, IFormFile[] images, int advertiserId)
    {
        try
        {
            if (id <= 0)
                throw new ArgumentException("Advertisement ID must be greater than 0", nameof(id));

            if (images == null || !images.Any())
                throw new ArgumentException("At least one image must be provided", nameof(images));

            if (advertiserId <= 0)
                throw new ArgumentException("Advertiser ID must be greater than 0", nameof(advertiserId));

            var advertisement = await _context.Advertisements
                .FirstOrDefaultAsync(a => a.AdvertisementId == id && a.AdvertiserId == advertiserId);
            
            if (advertisement == null)
                throw new InvalidOperationException($"Advertisement with ID {id} not found for advertiser {advertiserId}");

            var imagePaths = await _fileStorage.SaveAdvertisementImagesAsync(advertisement.AdvertisementName, images);
            
            foreach (var imagePath in imagePaths)
            {
                var advertisementImage = new AdvertisementImage
                {
                    AdvertisementId = id,
                    ImagePath = imagePath,
                    UploadedDate = DateTime.UtcNow
                };
                _context.AdvertisementImages.Add(advertisementImage);
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Added {ImageCount} images to advertisement {AdvertisementName} with ID {AdvertisementId} for advertiser {AdvertiserId}", 
                imagePaths.Length, advertisement.AdvertisementName, id, advertiserId);

            return imagePaths;
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogError(ex, "Argument validation error in AddImagesToAdvertisement: {Message}", ex.Message);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in AddImagesToAdvertisement: {Message}", ex.Message);
            throw;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Business logic error in AddImagesToAdvertisement: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in AddImagesToAdvertisement: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to add images due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in AddImagesToAdvertisement for ID {AdvertisementId}, advertiser {AdvertiserId}: {Message}", 
                id, advertiserId, ex.Message);
            throw new InvalidOperationException("Failed to add images due to an unexpected error", ex);
        }
    }

    public async Task<bool> DeleteAdvertisementImageAsync(int advertisementId, int imageId, int advertiserId)
    {
        try
        {
            if (advertisementId <= 0)
                throw new ArgumentException("Advertisement ID must be greater than 0", nameof(advertisementId));

            if (imageId <= 0)
                throw new ArgumentException("Image ID must be greater than 0", nameof(imageId));

            if (advertiserId <= 0)
                throw new ArgumentException("Advertiser ID must be greater than 0", nameof(advertiserId));

            var image = await _context.AdvertisementImages
                .Include(i => i.Advertisement)
                .FirstOrDefaultAsync(i => i.ImageId == imageId && 
                                         i.AdvertisementId == advertisementId && 
                                         i.Advertisement.AdvertiserId == advertiserId);
            
            if (image == null)
            {
                _logger.LogWarning("Attempt to delete non-existent image with ID {ImageId} from advertisement {AdvertisementId} for advertiser {AdvertiserId}", 
                    imageId, advertisementId, advertiserId);
                return false;
            }

            // Delete physical file
            await _fileStorage.DeleteImageAsync(image.ImagePath);

            // Delete from database
            _context.AdvertisementImages.Remove(image);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Image deleted successfully: {ImagePath} from advertisement {AdvertisementName}", 
                image.ImagePath, image.Advertisement.AdvertisementName);

            return true;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in DeleteAdvertisementImage: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in DeleteAdvertisementImage: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to delete image due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in DeleteAdvertisementImage for advertisement {AdvertisementId}, image {ImageId}, advertiser {AdvertiserId}: {Message}", 
                advertisementId, imageId, advertiserId, ex.Message);
            throw new InvalidOperationException("Failed to delete image due to an unexpected error", ex);
        }
    }

    public async Task<(List<AdvertisementResponse> Advertisements, int TotalCount)> GetAdvertisementsAsync(int advertiserId, int page, int pageSize)
    {
        try
        {
            if (advertiserId <= 0)
                throw new ArgumentException("Advertiser ID must be greater than 0", nameof(advertiserId));

            if (page <= 0)
                throw new ArgumentException("Page must be greater than 0", nameof(page));

            if (pageSize <= 0 || pageSize > 100)
                throw new ArgumentException("Page size must be between 1 and 100", nameof(pageSize));

            var query = _context.Advertisements
                .Where(a => a.AdvertiserId == advertiserId);

            var totalCount = await query.CountAsync();

            var advertisements = await query
                .Include(a => a.Images)
                .Include(a => a.Advertiser)
                .OrderByDescending(a => a.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var responses = advertisements.Select(a => _mapper.Map<AdvertisementResponse>(a)).ToList();

            _logger.LogInformation("Retrieved {AdvertisementCount} advertisements out of {TotalCount} total for advertiser {AdvertiserId}", 
                responses.Count, totalCount, advertiserId);

            return (responses, totalCount);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in GetAdvertisements: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetAdvertisements for advertiser {AdvertiserId}: {Message}", advertiserId, ex.Message);
            throw new InvalidOperationException("Failed to retrieve advertisements due to an unexpected error", ex);
        }
    }

    public async Task<List<string>> GetTopAdvertisementImagesAsync()
    {
        try
        {
            // Get random advertisement images for public display
            var images = await _context.AdvertisementImages
                .OrderBy(r => Guid.NewGuid()) // Random order
                .Take(10)
                .Select(i => i.ImagePath)
                .ToListAsync();

            _logger.LogInformation("Retrieved {ImageCount} top advertisement images", images.Count);

            return images;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetTopAdvertisementImages: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to retrieve top advertisement images due to an unexpected error", ex);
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