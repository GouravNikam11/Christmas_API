using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.DTOs.Auth;

public class AdvertiserLoginRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MinLength(6)]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
} 