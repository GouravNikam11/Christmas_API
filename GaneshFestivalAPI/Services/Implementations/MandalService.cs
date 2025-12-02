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
    private readonly ILogger<MandalService> _logger;

    public MandalService(AppDbContext context, IFileStorage fileStorage, IMapper mapper, ILogger<MandalService> logger)
    {
        _context = context;
        _fileStorage = fileStorage;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<MandalResponse> CreateMandalAsync(MandalCreateRequest request, IFormFile[] images)
    {
        try
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Mandal creation request cannot be null");

            if (images == null)
                throw new ArgumentNullException(nameof(images), "Images cannot be null");

            // Check if mandal name already exists
            var existingMandal = await _context.Mandals
                .FirstOrDefaultAsync(m => m.MandalName == request.MandalName);

            if (existingMandal != null)
                throw new InvalidOperationException($"A mandal with the name '{request.MandalName}' already exists");

            var mandal = new Mandal
            {
                MandalName = request.MandalName,
                Area = request.Area,
                Address = request.Address,
                Description = request.Description,
                ContactNumber = request.ContactNumber,
                CreatedBy = request.CreatedBy,
                CreatedDate = DateTime.UtcNow,
                IsHomeGanesh = request.IsHomeGanesh
            };

            // Add events if provided
            if (request.Events != null && request.Events.Any())
            {
                foreach (var eventRequest in request.Events)
                {
                    mandal.Events.Add(new MandalEvent
                    {
                        EventName = eventRequest.EventName,
                        EventDate = eventRequest.EventDate,
                        EventDescription = eventRequest.EventDescription
                    });
                }
            }

            _context.Mandals.Add(mandal);
            await _context.SaveChangesAsync();

            // Save images if provided
            if (images.Any())
            {
                var imagePaths = await _fileStorage.SaveMandalImagesAsync(request.MandalName, images);
                
                foreach (var imagePath in imagePaths)
                {
                    mandal.Images.Add(new MandalImage
                    {
                        ImagePath = imagePath,
                        UploadedDate = DateTime.UtcNow
                    });
                }
                
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("Mandal created successfully: {MandalName} with ID {MandalId}", request.MandalName, mandal.MandalId);

            return await GetMandalByIdAsync(mandal.MandalId) ?? 
                throw new InvalidOperationException("Failed to retrieve created mandal");
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogError(ex, "Argument validation error in CreateMandal: {Message}", ex.Message);
            throw;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Business logic error in CreateMandal: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in CreateMandal: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to create mandal due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in CreateMandal: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to create mandal due to an unexpected error", ex);
        }
    }

    public async Task<MandalResponse?> GetMandalByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
                throw new ArgumentException("Mandal ID must be greater than 0", nameof(id));

            var mandal = await _context.Mandals
                .Include(m => m.Images)
                .Include(m => m.Events)
                .Include(m => m.CreatedByUser)
                .FirstOrDefaultAsync(m => m.MandalId == id);

            if (mandal == null)
            {
                _logger.LogWarning("Mandal not found with ID: {MandalId}", id);
                return null;
            }

            var response = _mapper.Map<MandalResponse>(mandal);
            
            // Get like and view counts
            response.LikeCount = await _context.MandalLikes.CountAsync(l => l.MandalId == id);
            response.ViewCount = await _context.MandalViews.CountAsync(v => v.MandalId == id);

            return response;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in GetMandalById: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetMandalById for ID {MandalId}: {Message}", id, ex.Message);
            throw new InvalidOperationException("Failed to retrieve mandal due to an unexpected error", ex);
        }
    }

    // public async Task<MandalResponse> UpdateMandalAsync(int id, MandalUpdateRequest request)
    // {
    //     try
    //     {
    //         if (id <= 0)
    //             throw new ArgumentException("Mandal ID must be greater than 0", nameof(id));

    //         if (request == null)
    //             throw new ArgumentNullException(nameof(request), "Update request cannot be null");

    //         var mandal = await _context.Mandals
    //             .Include(m => m.Images)
    //             .FirstOrDefaultAsync(m => m.MandalId == id);

    //         if (mandal == null)
    //             throw new InvalidOperationException($"Mandal with ID {id} not found");

    //         bool needsFolderUpdate = false;
    //         string oldName = mandal.MandalName;

    //         // Update fields if provided
    //         if (!string.IsNullOrWhiteSpace(request.MandalName) && request.MandalName != mandal.MandalName)
    //         {
    //             // Check if new name already exists
    //             var existingMandal = await _context.Mandals
    //                 .FirstOrDefaultAsync(m => m.MandalName == request.MandalName && m.MandalId != id);

    //             if (existingMandal != null)
    //                 throw new InvalidOperationException($"A mandal with the name '{request.MandalName}' already exists");

    //             mandal.MandalName = request.MandalName;
    //             needsFolderUpdate = true;
    //         }

    //         if (!string.IsNullOrWhiteSpace(request.Area))
    //             mandal.Area = request.Area;

    //         if (!string.IsNullOrWhiteSpace(request.Address))
    //             mandal.Address = request.Address;

    //         if (!string.IsNullOrWhiteSpace(request.Description))
    //             mandal.Description = request.Description;

    //         if (needsFolderUpdate)
    //         {
    //             // Rename folder if images exist
    //             if (mandal.Images.Any())
    //             {
    //                 await _fileStorage.RenameMandalFolderAsync(oldName, request.MandalName!);
                    
    //                 // Update image paths in database - extract old and new folder names
    //                 var oldFolderName = SanitizeFolderName(oldName);
    //                 var newFolderName = SanitizeFolderName(request.MandalName!);
                    
    //                 foreach (var image in mandal.Images)
    //                 {
    //                     var oldPath = image.ImagePath;
    //                     var newPath = oldPath.Replace($"/Mandals/{oldFolderName}/", $"/Mandals/{newFolderName}/");
    //                     image.ImagePath = newPath;
    //                 }
    //             }
    //         }

    //         await _context.SaveChangesAsync();

    //         // After updating mandal, ensure related events are updated/created
    //         var hasEvents = await _context.MandalEvents.AnyAsync(e => e.MandalId == mandal.MandalId);
    //         if (hasEvents)
    //         {
    //             // If mandal name changed, update existing events' names
    //             if (needsFolderUpdate)
    //             {
    //                 var eventsToUpdate = await _context.MandalEvents
    //                     .Where(e => e.MandalId == mandal.MandalId)
    //                     .ToListAsync();

    //                 foreach (var mandalEvent in eventsToUpdate)
    //                 {
    //                     mandalEvent.EventName = $"{mandal.MandalName} Event";
    //                 }

    //                 await _context.SaveChangesAsync();
    //                 _logger.LogInformation("Updated {EventCount} events for mandal {MandalId} after name change", eventsToUpdate.Count, mandal.MandalId);
    //             }
    //         }
    //         else
    //         {
    //             // Create a default event when none exist for this mandal
    //             var defaultEvent = new MandalEvent
    //             {
    //                 MandalId = mandal.MandalId,
    //                 EventName = $"{mandal.MandalName} Event",
    //                 EventDate = null,
    //                 EventDescription = null
    //             };
    //             _context.MandalEvents.Add(defaultEvent);
    //             await _context.SaveChangesAsync();
    //             _logger.LogInformation("Created default event for mandal {MandalId} after update", mandal.MandalId);
    //         }

    //         _logger.LogInformation("Mandal updated successfully: {MandalName} with ID {MandalId}", mandal.MandalName, id);

    //         return await GetMandalByIdAsync(id) ?? 
    //             throw new InvalidOperationException("Failed to retrieve updated mandal");
    //     }
    //     catch (ArgumentNullException ex)
    //     {
    //         _logger.LogError(ex, "Argument validation error in UpdateMandal: {Message}", ex.Message);
    //         throw;
    //     }
    //     catch (ArgumentException ex)
    //     {
    //         _logger.LogError(ex, "Invalid argument in UpdateMandal: {Message}", ex.Message);
    //         throw;
    //     }
    //     catch (InvalidOperationException ex)
    //     {
    //         _logger.LogError(ex, "Business logic error in UpdateMandal: {Message}", ex.Message);
    //         throw;
    //     }
    //     catch (DbUpdateException ex)
    //     {
    //         _logger.LogError(ex, "Database error in UpdateMandal: {Message}", ex.Message);
    //         throw new InvalidOperationException("Failed to update mandal due to database error", ex);
    //     }
    //     catch (Exception ex)
    //     {
    //         _logger.LogError(ex, "Unexpected error in UpdateMandal for ID {MandalId}: {Message}", id, ex.Message);
    //         throw new InvalidOperationException("Failed to update mandal due to an unexpected error", ex);
    //     }
    // }



    public async Task<MandalResponse> UpdateMandalAsync(int id, MandalUpdateRequest request)
{
	try
	{
		if (id <= 0)
			throw new ArgumentException("Mandal ID must be greater than 0", nameof(id));

		if (request == null)
			throw new ArgumentNullException(nameof(request), "Update request cannot be null");

		var mandal = await _context.Mandals
			.Include(m => m.Images)
			.FirstOrDefaultAsync(m => m.MandalId == id);

		if (mandal == null)
			throw new InvalidOperationException($"Mandal with ID {id} not found");

		bool needsFolderUpdate = false;
		string oldName = mandal.MandalName;

		// Update fields if provided
		if (!string.IsNullOrWhiteSpace(request.MandalName) && request.MandalName != mandal.MandalName)
		{
			// Check if new name already exists
			var existingMandal = await _context.Mandals
				.FirstOrDefaultAsync(m => m.MandalName == request.MandalName && m.MandalId != id);

			if (existingMandal != null)
				throw new InvalidOperationException($"A mandal with the name '{request.MandalName}' already exists");

			mandal.MandalName = request.MandalName;
			needsFolderUpdate = true;
		}

		if (!string.IsNullOrWhiteSpace(request.Area))
			mandal.Area = request.Area;

		if (!string.IsNullOrWhiteSpace(request.Address))
			mandal.Address = request.Address;

		if (!string.IsNullOrWhiteSpace(request.Description))
			mandal.Description = request.Description;

		if (!string.IsNullOrWhiteSpace(request.ContactNumber))
			mandal.ContactNumber = request.ContactNumber;

		// Update IsHomeGanesh field if provided
		if (request.IsHomeGanesh.HasValue)
			mandal.IsHomeGanesh = request.IsHomeGanesh.Value;

		if (needsFolderUpdate)
		{
			// Rename folder if images exist
			if (mandal.Images.Any())
			{
				await _fileStorage.RenameMandalFolderAsync(oldName, request.MandalName!);

				// Update image paths in database - extract old and new folder names
				var oldFolderName = SanitizeFolderName(oldName);
				var newFolderName = SanitizeFolderName(request.MandalName!);

				foreach (var image in mandal.Images)
				{
					var oldPath = image.ImagePath;
					var newPath = oldPath.Replace($"/Mandals/{oldFolderName}/", $"/Mandals/{newFolderName}/");
					image.ImagePath = newPath;
				}
			}
		}

		// If request.Events is null or empty, delete all events for this mandal before saving
		if (request.Events == null || !request.Events.Any())
		{
			var deletedCount = await _context.MandalEvents
				.Where(e => e.MandalId == mandal.MandalId)
				.ExecuteDeleteAsync();
			_logger.LogInformation("Deleted {DeletedEventCount} events for mandal {MandalId} due to empty events update", deletedCount, mandal.MandalId);
		}

		await _context.SaveChangesAsync();

		// Event processing based on request.Events
		if (request.Events != null && request.Events.Any())
		{
			// Load existing events for this mandal once for in-memory matching
			var existingEvents = await _context.MandalEvents
				.Where(e => e.MandalId == mandal.MandalId)
				.ToListAsync();

			int updatedCount = 0;
			int createdCount = 0;

			foreach (var reqEvent in request.Events)
			{
				// Attempt to read an optional MandalEventId from the DTO via reflection (so we don't depend on it being present)
				int incomingEventId = 0;
				var idProp = reqEvent.GetType().GetProperty("MandalEventId");
				if (idProp != null && idProp.PropertyType == typeof(int))
				{
					incomingEventId = (int)idProp.GetValue(reqEvent)!;
				}

				MandalEvent? match = null;

				if (incomingEventId > 0)
				{
					match = existingEvents.FirstOrDefault(e => e.EventId == incomingEventId);
				}
				else
				{
					var requestedName = (reqEvent.EventName ?? string.Empty).Trim();
					DateTime? requestedDateOnly = reqEvent.EventDate?.Date;

					match = existingEvents.FirstOrDefault(e =>
						string.Equals(e.EventName.Trim(), requestedName, StringComparison.OrdinalIgnoreCase) &&
						(
							(!requestedDateOnly.HasValue && !e.EventDate.HasValue) ||
							(requestedDateOnly.HasValue && e.EventDate.HasValue && e.EventDate.Value.Date == requestedDateOnly.Value)
						)
					);
				}

				if (match != null)
				{
					bool changed = false;

					// EventName: update only if provided and changed
					if (!string.IsNullOrWhiteSpace(reqEvent.EventName) &&
						!string.Equals(match.EventName, reqEvent.EventName, StringComparison.Ordinal))
					{
						match.EventName = reqEvent.EventName!;
						changed = true;
					}

					// EventDate: compare only date part; allow clearing if null provided
					var requestedDateOnly = reqEvent.EventDate?.Date;
					var currentDateOnly = match.EventDate?.Date;

					bool datesDiffer =
						(requestedDateOnly.HasValue != match.EventDate.HasValue) ||
						(requestedDateOnly.HasValue && match.EventDate.HasValue && requestedDateOnly.Value != currentDateOnly);

					if (datesDiffer)
					{
						match.EventDate = reqEvent.EventDate; // may be null or a new value
						changed = true;
					}

					// EventDescription: update if changed (including null vs non-null)
					if (reqEvent.EventDescription != match.EventDescription)
					{
						match.EventDescription = reqEvent.EventDescription;
						changed = true;
					}

					if (changed)
					{
						updatedCount++;
					}
				}
				else
				{
					// Create new event only if we have a valid name
					if (!string.IsNullOrWhiteSpace(reqEvent.EventName))
					{
						var newEvent = new MandalEvent
						{
							MandalId = mandal.MandalId,
							EventName = reqEvent.EventName!,
							EventDate = reqEvent.EventDate,
							EventDescription = reqEvent.EventDescription
						};

						_context.MandalEvents.Add(newEvent);
						createdCount++;
					}
				}
			}

			if (updatedCount > 0 || createdCount > 0)
			{
				await _context.SaveChangesAsync();
				_logger.LogInformation(
					"Processed events for mandal {MandalId}: {UpdatedCount} updated, {CreatedCount} created",
					mandal.MandalId, updatedCount, createdCount);
			}
		}

		_logger.LogInformation("Mandal updated successfully: {MandalName} with ID {MandalId}", mandal.MandalName, id);

		return await GetMandalByIdAsync(id) ??
			throw new InvalidOperationException("Failed to retrieve updated mandal");
	}
	catch (ArgumentNullException ex)
	{
		_logger.LogError(ex, "Argument validation error in UpdateMandal: {Message}", ex.Message);
		throw;
	}
	catch (ArgumentException ex)
	{
		_logger.LogError(ex, "Invalid argument in UpdateMandal: {Message}", ex.Message);
		throw;
	}
	catch (InvalidOperationException ex)
	{
		_logger.LogError(ex, "Business logic error in UpdateMandal: {Message}", ex.Message);
		throw;
	}
	catch (DbUpdateException ex)
	{
		_logger.LogError(ex, "Database error in UpdateMandal: {Message}", ex.Message);
		throw new InvalidOperationException("Failed to update mandal due to database error", ex);
	}
	catch (Exception ex)
	{
		_logger.LogError(ex, "Unexpected error in UpdateMandal for ID {MandalId}: {Message}", id, ex.Message);
		throw new InvalidOperationException("Failed to update mandal due to an unexpected error", ex);
	}
}

    public async Task<bool> DeleteMandalAsync(int id)
    {
        try
        {
            if (id <= 0)
                throw new ArgumentException("Mandal ID must be greater than 0", nameof(id));

            var mandal = await _context.Mandals
                .Include(m => m.Images)
                .FirstOrDefaultAsync(m => m.MandalId == id);

            if (mandal == null)
            {
                _logger.LogWarning("Attempt to delete non-existent mandal with ID: {MandalId}", id);
                return false;
            }

            // Delete associated folder
            if (mandal.Images.Any())
            {
                var folderName = SanitizeFolderName(mandal.MandalName);
                await _fileStorage.DeleteFolderAsync($"uploads/Mandals/{folderName}");
            }

            _context.Mandals.Remove(mandal);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Mandal deleted successfully: {MandalName} with ID {MandalId}", mandal.MandalName, id);

            return true;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in DeleteMandal: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in DeleteMandal: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to delete mandal due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in DeleteMandal for ID {MandalId}: {Message}", id, ex.Message);
            throw new InvalidOperationException("Failed to delete mandal due to an unexpected error", ex);
        }
    }

    public async Task<string[]> AddImagesToMandalAsync(int id, IFormFile[] images)
    {
        try
        {
            if (id <= 0)
                throw new ArgumentException("Mandal ID must be greater than 0", nameof(id));

            if (images == null || !images.Any())
                throw new ArgumentException("At least one image must be provided", nameof(images));

            var mandal = await _context.Mandals
                .Include(m => m.Images)
                .FirstOrDefaultAsync(m => m.MandalId == id);

            if (mandal == null)
                throw new InvalidOperationException($"Mandal with ID {id} not found");

            var imagePaths = await _fileStorage.SaveMandalImagesAsync(mandal.MandalName, images);
            
            foreach (var imagePath in imagePaths)
            {
                mandal.Images.Add(new MandalImage
                {
                    ImagePath = imagePath,
                    UploadedDate = DateTime.UtcNow
                });
            }
            
            await _context.SaveChangesAsync();

            _logger.LogInformation("Added {ImageCount} images to mandal {MandalName} with ID {MandalId}", 
                imagePaths.Length, mandal.MandalName, id);

            return imagePaths;
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogError(ex, "Argument validation error in AddImagesToMandal: {Message}", ex.Message);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in AddImagesToMandal: {Message}", ex.Message);
            throw;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Business logic error in AddImagesToMandal: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in AddImagesToMandal: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to add images due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in AddImagesToMandal for ID {MandalId}: {Message}", id, ex.Message);
            throw new InvalidOperationException("Failed to add images due to an unexpected error", ex);
        }
    }

    public async Task<bool> DeleteMandalImageAsync(int mandalId, int imageId)
    {
        try
        {
            if (mandalId <= 0)
                throw new ArgumentException("Mandal ID must be greater than 0", nameof(mandalId));

            if (imageId <= 0)
                throw new ArgumentException("Image ID must be greater than 0", nameof(imageId));

            var image = await _context.MandalImages
                .Include(mi => mi.Mandal)
                .FirstOrDefaultAsync(mi => mi.ImageId == imageId && mi.MandalId == mandalId);

            if (image == null)
            {
                _logger.LogWarning("Attempt to delete non-existent image with ID {ImageId} from mandal {MandalId}", 
                    imageId, mandalId);
                return false;
            }

            // Delete file from storage
            await _fileStorage.DeleteImageAsync(image.ImagePath);

            // Remove from database
            _context.MandalImages.Remove(image);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Image deleted successfully: {ImagePath} from mandal {MandalName}", 
                image.ImagePath, image.Mandal.MandalName);

            return true;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in DeleteMandalImage: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in DeleteMandalImage: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to delete image due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in DeleteMandalImage for mandal {MandalId}, image {ImageId}: {Message}", 
                mandalId, imageId, ex.Message);
            throw new InvalidOperationException("Failed to delete image due to an unexpected error", ex);
        }
    }

    public async Task<(List<MandalResponse> Mandals, int TotalCount)> GetMandalsAsync(string? search, string? area, int page, int pageSize)
    {
        try
        {
            if (page <= 0)
                throw new ArgumentException("Page must be greater than 0", nameof(page));

            if (pageSize <= 0 || pageSize > 100)
                throw new ArgumentException("Page size must be between 1 and 100", nameof(pageSize));

            var query = _context.Mandals
                .Include(m => m.Images)
                .Include(m => m.Events)
                .Include(m => m.CreatedByUser)
                .Where(m => m.IsHomeGanesh == false) // Only fetch regular mandals (not home Ganesh)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(m => 
                    m.MandalName.ToLower().Contains(searchLower) || 
                    (m.Area != null && m.Area.ToLower().Contains(searchLower)) || 
                    (m.Description != null && m.Description.ToLower().Contains(searchLower)));
            }

            // Apply area filter
            if (!string.IsNullOrWhiteSpace(area))
            {
                var areaLower = area.ToLower();
                query = query.Where(m => m.Area != null && m.Area.ToLower().Contains(areaLower));
            }

            var totalCount = await query.CountAsync();

            var mandals = await query
                .OrderByDescending(m => m.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var responses = new List<MandalResponse>();
            foreach (var mandal in mandals)
            {
                var response = _mapper.Map<MandalResponse>(mandal);
                response.LikeCount = await _context.MandalLikes.CountAsync(l => l.MandalId == mandal.MandalId);
                response.ViewCount = await _context.MandalViews.CountAsync(v => v.MandalId == mandal.MandalId);
                responses.Add(response);
            }

            _logger.LogInformation("Retrieved {MandalCount} regular mandals out of {TotalCount} total", 
                responses.Count, totalCount);

            return (responses, totalCount);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in GetMandals: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetMandals: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to retrieve mandals due to an unexpected error", ex);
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

    public async Task<(List<MandalResponse> Mandals, int TotalCount)> GetAllMandalsAsync(string? search, string? area, int page, int pageSize)
    {
        try
        {
            if (page <= 0)
                throw new ArgumentException("Page must be greater than 0", nameof(page));

            if (pageSize <= 0 || pageSize > 100)
                throw new ArgumentException("Page size must be between 1 and 100", nameof(pageSize));

            var query = _context.Mandals
                .Include(m => m.Images)
                .Include(m => m.Events)
                .Include(m => m.CreatedByUser)
                .AsQueryable(); // No filtering - returns ALL mandals

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(m => 
                    m.MandalName.ToLower().Contains(searchLower) || 
                    (m.Area != null && m.Area.ToLower().Contains(searchLower)) || 
                    (m.Description != null && m.Description.ToLower().Contains(searchLower)));
            }

            // Apply area filter
            if (!string.IsNullOrWhiteSpace(area))
            {
                var areaLower = area.ToLower();
                query = query.Where(m => m.Area != null && m.Area.ToLower().Contains(areaLower));
            }

            var totalCount = await query.CountAsync();

            var mandals = await query
                .OrderByDescending(m => m.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var responses = new List<MandalResponse>();
            foreach (var mandal in mandals)
            {
                var response = _mapper.Map<MandalResponse>(mandal);
                response.LikeCount = await _context.MandalLikes.CountAsync(l => l.MandalId == mandal.MandalId);
                response.ViewCount = await _context.MandalViews.CountAsync(v => v.MandalId == mandal.MandalId);
                responses.Add(response);
            }

            _logger.LogInformation("Retrieved {MandalCount} all mandals out of {TotalCount} total with search: '{Search}' and area: '{Area}'", 
                responses.Count, totalCount, search ?? "none", area ?? "none");

            return (responses, totalCount);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in GetAllMandals: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetAllMandals: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to retrieve all mandals due to an unexpected error", ex);
        }
    }

    //public async Task<(List<MandalResponse> Mandals, int TotalCount)> GetAllHomeGaneshMandalsAsync(string? search, string? area, int page, int pageSize)
    //{
    //    try
    //    {
    //        if (page <= 0)
    //            throw new ArgumentException("Page must be greater than 0", nameof(page));

    //        if (pageSize <= 0 || pageSize > 100)
    //            throw new ArgumentException("Page size must be between 1 and 100", nameof(pageSize));

    //        var query = _context.Mandals
    //            .Include(m => m.Images)
    //            .Include(m => m.Events)
    //            .Include(m => m.CreatedByUser)
    //            .Where(m => m.IsHomeGanesh == true)
    //            .AsQueryable();

    //        // Apply search filter
    //        if (!string.IsNullOrWhiteSpace(search))
    //        {
    //            var searchLower = search.ToLower();
    //            query = query.Where(m => 
    //                m.MandalName.ToLower().Contains(searchLower) || 
    //                (m.Area != null && m.Area.ToLower().Contains(searchLower)) || 
    //                (m.Description != null && m.Description.ToLower().Contains(searchLower)));
    //        }

    //        // Apply area filter
    //        if (!string.IsNullOrWhiteSpace(area))
    //        {
    //            var areaLower = area.ToLower();
    //            query = query.Where(m => m.Area != null && m.Area.ToLower().Contains(areaLower));
    //        }

    //        var totalCount = await query.CountAsync();

    //        var mandals = await query
    //            .OrderByDescending(m => m.CreatedDate)
    //            .Skip((page - 1) * pageSize)
    //            .Take(pageSize)
    //            .ToListAsync();

    //        var responses = new List<MandalResponse>();
    //        foreach (var mandal in mandals)
    //        {
    //            var response = _mapper.Map<MandalResponse>(mandal);
    //            response.LikeCount = await _context.MandalLikes.CountAsync(l => l.MandalId == mandal.MandalId);
    //            response.ViewCount = await _context.MandalViews.CountAsync(v => v.MandalId == mandal.MandalId);
    //            responses.Add(response);
    //        }

    //        _logger.LogInformation("Retrieved {MandalCount} home Ganesh mandals out of {TotalCount} total with search: '{Search}' and area: '{Area}'", 
    //            responses.Count, totalCount, search ?? "none", area ?? "none");

    //        return (responses, totalCount);
    //    }
    //    catch (ArgumentException ex)
    //    {
    //        _logger.LogError(ex, "Invalid argument in GetAllHomeGaneshMandals: {Message}", ex.Message);
    //        throw;
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Unexpected error in GetAllHomeGaneshMandals: {Message}", ex.Message);
    //        throw new InvalidOperationException("Failed to retrieve home Ganesh mandals due to an unexpected error", ex);
    //    }
    //}


    public async Task<(List<MandalResponse> Mandals, int TotalCount)> GetAllHomeGaneshMandalsAsync(string? search, string? area, int page, int pageSize)
    {
        try
        {
            if (page <= 0)
                throw new ArgumentException("Page must be greater than 0", nameof(page));

            if (pageSize <= 0 || pageSize > 100)
                throw new ArgumentException("Page size must be between 1 and 100", nameof(pageSize));

            var query = _context.Mandals
                .Include(m => m.Images)
                .Include(m => m.Events)
                .Include(m => m.CreatedByUser)
                .Where(m => m.IsHomeGanesh == true)
                .AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(m =>
                    m.MandalName.ToLower().Contains(searchLower) ||
                    (m.Area != null && m.Area.ToLower().Contains(searchLower)) ||
                    (m.Description != null && m.Description.ToLower().Contains(searchLower)));
            }

            // Apply area filter
            if (!string.IsNullOrWhiteSpace(area))
            {
                var areaLower = area.ToLower();
                query = query.Where(m => m.Area != null && m.Area.ToLower().Contains(areaLower));
            }

            var totalCount = await query.CountAsync();

            // Project with view count before ordering + pagination
            var mandalsWithCounts = await query
                .Select(m => new
                {
                    Mandal = m,
                    ViewCount = _context.MandalViews.Count(v => v.MandalId == m.MandalId),
                    LikeCount = _context.MandalLikes.Count(l => l.MandalId == m.MandalId)
                })
                .OrderByDescending(x => x.ViewCount) //Order by views
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var responses = new List<MandalResponse>();
            foreach (var item in mandalsWithCounts)
            {
                var response = _mapper.Map<MandalResponse>(item.Mandal);
                response.ViewCount = item.ViewCount;
                response.LikeCount = item.LikeCount;
                responses.Add(response);
            }

            _logger.LogInformation("Retrieved {MandalCount} home Ganesh mandals out of {TotalCount} total with search: '{Search}' and area: '{Area}', ordered by ViewCount",
                responses.Count, totalCount, search ?? "none", area ?? "none");

            return (responses, totalCount);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in GetAllHomeGaneshMandals: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetAllHomeGaneshMandals: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to retrieve home Ganesh mandals due to an unexpected error", ex);
        }
    }

}