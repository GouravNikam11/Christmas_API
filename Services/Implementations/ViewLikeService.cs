using GaneshFestivalAPI.Data;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaneshFestivalAPI.Services.Implementations;

public class ViewLikeService : IViewLikeService
{
    private readonly AppDbContext _context;

    public ViewLikeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> RecordViewAsync(int mandalId, string userIdentifier)
    {
        var existingView = await _context.MandalViews
            .FirstOrDefaultAsync(v => v.MandalId == mandalId && v.UserIdentifier == userIdentifier);

        if (existingView != null)
            return false; // Already viewed

        var view = new Entities.MandalView
        {
            MandalId = mandalId,
            UserIdentifier = userIdentifier,
            CreatedAt = DateTime.UtcNow
        };

        _context.MandalViews.Add(view);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ToggleLikeAsync(int mandalId, string userIdentifier)
    {
        var existingLike = await _context.MandalLikes
            .FirstOrDefaultAsync(l => l.MandalId == mandalId && l.UserIdentifier == userIdentifier);

        if (existingLike != null)
        {
            // Unlike
            _context.MandalLikes.Remove(existingLike);
            await _context.SaveChangesAsync();
            return false;
        }
        else
        {
            // Like
            var like = new Entities.MandalLike
            {
                MandalId = mandalId,
                UserIdentifier = userIdentifier,
                CreatedAt = DateTime.UtcNow
            };

            _context.MandalLikes.Add(like);
            await _context.SaveChangesAsync();
            return true;
        }
    }

    public async Task<int> GetLikeCountAsync(int mandalId)
    {
        return await _context.MandalLikes
            .CountAsync(l => l.MandalId == mandalId);
    }

    public async Task<int> GetViewCountAsync(int mandalId)
    {
        return await _context.MandalViews
            .CountAsync(v => v.MandalId == mandalId);
    }
} 