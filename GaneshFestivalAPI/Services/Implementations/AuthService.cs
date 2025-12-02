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
    private readonly ILogger<AuthService> _logger;

    public AuthService(AppDbContext context, JwtTokenGenerator jwtTokenGenerator, ILogger<AuthService> logger)
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
        _logger = logger;
    }

    public async Task<AuthResponse?> AuthenticateAdminAsync(AdminLoginRequest request)
    {
        try
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Login request cannot be null");

            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Email and password are required");

            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(a => a.Email == request.Email);

            if (admin == null)
            {
                _logger.LogWarning("Admin login attempt with non-existent email: {Email}", request.Email);
                return null;
            }

            if (!BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
            {
                _logger.LogWarning("Admin login attempt with invalid password for email: {Email}", request.Email);
                return null;
            }

            // Update last login
            admin.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = _jwtTokenGenerator.GenerateToken(
                admin.AdminId.ToString(),
                "Admin",
                admin.FullName,
                admin.Email
            );

            _logger.LogInformation("Admin login successful for email: {Email}", request.Email);

            return new AuthResponse
            {
                Token = token,
                Role = "Admin",
                Name = admin.FullName,
                Email = admin.Email,
                ExpiresAt = DateTime.UtcNow.AddMinutes(120) // This should match JWT expiry
            };
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogError(ex, "Argument validation error in AdminLogin: {Message}", ex.Message);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in AdminLogin: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update error while updating admin last login: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to update login information", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in AdminLogin for email: {Email}", request?.Email);
            throw new InvalidOperationException("Authentication failed due to an unexpected error", ex);
        }
    }

    public async Task<AuthResponse?> AuthenticateAdvertiserAsync(AdvertiserLoginRequest request)
    {
        try
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Login request cannot be null");

            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Email and password are required");

            var advertiser = await _context.Advertisers
                .FirstOrDefaultAsync(a => a.Email == request.Email);

            if (advertiser == null)
            {
                _logger.LogWarning("Advertiser login attempt with non-existent email: {Email}", request.Email);
                return null;
            }

            if (!BCrypt.Net.BCrypt.Verify(request.Password, advertiser.PasswordHash))
            {
                _logger.LogWarning("Advertiser login attempt with invalid password for email: {Email}", request.Email);
                return null;
            }

            // Update last login
            advertiser.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = _jwtTokenGenerator.GenerateToken(
                advertiser.AdvertiserId.ToString(),
                "Advertiser",
                advertiser.Name,
                advertiser.Email
            );

            _logger.LogInformation("Advertiser login successful for email: {Email}", request.Email);

            return new AuthResponse
            {
                Token = token,
                Role = "Advertiser",
                Name = advertiser.Name,
                Email = advertiser.Email,
                ExpiresAt = DateTime.UtcNow.AddMinutes(120) // This should match JWT expiry
            };
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogError(ex, "Argument validation error in AdvertiserLogin: {Message}", ex.Message);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid argument in AdvertiserLogin: {Message}", ex.Message);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update error while updating advertiser last login: {Message}", ex.Message);
            throw new InvalidOperationException("Failed to update login information", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in AdvertiserLogin for email: {Email}", request?.Email);
            throw new InvalidOperationException("Authentication failed due to an unexpected error", ex);
        }
    }
}