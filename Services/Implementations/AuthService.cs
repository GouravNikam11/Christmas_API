using BCrypt.Net;
using GaneshFestivalAPI.Data;
using GaneshFestivalAPI.DTOs.Auth;
using GaneshFestivalAPI.Helpers;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaneshFestivalAPI.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly JwtTokenGenerator _jwtTokenGenerator;

    public AuthService(AppDbContext context, JwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse?> AuthenticateAdminAsync(AdminLoginRequest request)
    {
        var admin = await _context.AdminUsers
            .FirstOrDefaultAsync(a => a.Email == request.Email);

        if (admin == null || !BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
            return null;

        // Update last login
        admin.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var token = _jwtTokenGenerator.GenerateToken(
            admin.AdminUserId.ToString(),
            "Admin",
            admin.Name,
            admin.Email
        );

        return new AuthResponse
        {
            Token = token,
            Role = "Admin",
            Name = admin.Name,
            Email = admin.Email,
            ExpiresAt = DateTime.UtcNow.AddMinutes(120) // This should match JWT expiry
        };
    }

    public async Task<AuthResponse?> AuthenticateAdvertiserAsync(AdvertiserLoginRequest request)
    {
        var advertiser = await _context.Advertisers
            .FirstOrDefaultAsync(a => a.Email == request.Email);

        if (advertiser == null || !BCrypt.Net.BCrypt.Verify(request.Password, advertiser.PasswordHash))
            return null;

        // Update last login
        advertiser.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var token = _jwtTokenGenerator.GenerateToken(
            advertiser.AdvertiserId.ToString(),
            "Advertiser",
            advertiser.Name,
            advertiser.Email
        );

        return new AuthResponse
        {
            Token = token,
            Role = "Advertiser",
            Name = advertiser.Name,
            Email = advertiser.Email,
            ExpiresAt = DateTime.UtcNow.AddMinutes(120) // This should match JWT expiry
        };
    }
} 