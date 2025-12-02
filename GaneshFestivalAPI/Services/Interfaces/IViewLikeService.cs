namespace GaneshFestivalAPI.Services.Interfaces;

public interface IViewLikeService
{
    Task<bool> RecordViewAsync(int mandalId, string userIdentifier);
    Task<bool> ToggleLikeAsync(int mandalId, string userIdentifier);
    Task<int> GetLikeCountAsync(int mandalId);
    Task<int> GetViewCountAsync(int mandalId);
} 