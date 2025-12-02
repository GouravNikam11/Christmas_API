using GaneshFestivalAPI.Data;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaneshFestivalAPI.Services.Implementations;

public class ViewLikeService : IViewLikeService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ViewLikeService> _logger;

    public ViewLikeService(AppDbContext context, ILogger<ViewLikeService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<bool> RecordViewAsync(int mandalId, string userIdentifier)
    {
        try
        {
            if (mandalId <= 0)
                throw new ArgumentException("Mandal ID must be greater than 0", nameof(mandalId));

            if (string.IsNullOrWhiteSpace(userIdentifier))
                throw new ArgumentException("User identifier cannot be null or empty", nameof(userIdentifier));

            var existingView = await _context.MandalViews
                .FirstOrDefaultAsync(v => v.MandalId == mandalId && v.UserIdentifier == userIdentifier);

            if (existingView != null)
            {
                _logger.LogDebug("View already recorded for mandal {MandalId} by user {UserIdentifier}", mandalId, userIdentifier);
                return false; // Already viewed
            }

            var view = new Entities.MandalView
            {
                MandalId = mandalId,
                UserIdentifier = userIdentifier,
                ViewedDate = DateTime.UtcNow
            };

            _context.MandalViews.Add(view);
            await _context.SaveChangesAsync();

            _logger.LogInformation("View recorded successfully for mandal {MandalId} by user {UserIdentifier}", mandalId, userIdentifier);

            return true;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in RecordView: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in RecordView: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to record view due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in RecordView for mandal {MandalId}, user {UserIdentifier}: {Message}", 
                mandalId, userIdentifier, ex.Message);
            throw new InvalidOperationException("Failed to record view due to an unexpected error", ex);
        }
    }

    public async Task<bool> ToggleLikeAsync(int mandalId, string userIdentifier)
    {
        try
        {
            if (mandalId <= 0)
                throw new ArgumentException("Mandal ID must be greater than 0", nameof(mandalId));

            if (string.IsNullOrWhiteSpace(userIdentifier))
                throw new ArgumentException("User identifier cannot be null or empty", nameof(userIdentifier));

            var existingLike = await _context.MandalLikes
                .FirstOrDefaultAsync(l => l.MandalId == mandalId && l.UserIdentifier == userIdentifier);

            if (existingLike != null)
            {
                // Unlike
                _context.MandalLikes.Remove(existingLike);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Like removed for mandal {MandalId} by user {UserIdentifier}", mandalId, userIdentifier);
                return false;
            }
            else
            {
                // Like
                var like = new Entities.MandalLike
                {
                    MandalId = mandalId,
                    UserIdentifier = userIdentifier,
                    LikedDate = DateTime.UtcNow
                };

                _context.MandalLikes.Add(like);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Like added for mandal {MandalId} by user {UserIdentifier}", mandalId, userIdentifier);
                return true;
            }
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in ToggleLike: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error in ToggleLike: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to toggle like due to database error", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in ToggleLike for mandal {MandalId}, user {UserIdentifier}: {Message}", 
                mandalId, userIdentifier, ex.Message);
            throw new InvalidOperationException("Failed to toggle like due to an unexpected error", ex);
        }
    }

    public async Task<int> GetLikeCountAsync(int mandalId)
    {
        try
        {
            if (mandalId <= 0)
                throw new ArgumentException("Mandal ID must be greater than 0", nameof(mandalId));

            var count = await _context.MandalLikes
                .CountAsync(l => l.MandalId == mandalId);

            return count;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in GetLikeCount: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetLikeCount for mandal {MandalId}: {Message}", mandalId, ex.Message);
            throw new InvalidOperationException("Failed to get like count due to an unexpected error", ex);
        }
    }

    public async Task<int> GetViewCountAsync(int mandalId)
    {
        try
        {
            if (mandalId <= 0)
                throw new ArgumentException("Mandal ID must be greater than 0", nameof(mandalId));

            var count = await _context.MandalViews
                .CountAsync(v => v.MandalId == mandalId);

            return count;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in GetViewCount: {Message}", ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetViewCount for mandal {MandalId}: {Message}", mandalId, ex.Message);
            throw new InvalidOperationException("Failed to get view count due to an unexpected error", ex);
        }
    }
} 