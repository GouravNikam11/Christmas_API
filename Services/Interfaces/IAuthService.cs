using GaneshFestivalAPI.DTOs.Auth;

namespace GaneshFestivalAPI.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> AuthenticateAdminAsync(AdminLoginRequest request);
    Task<AuthResponse?> AuthenticateAdvertiserAsync(AdvertiserLoginRequest request);
} 