using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.Entities;

public class Advertiser
{
    [Key]
    public int AdvertiserId { get; set; }
    
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;
    
    [MaxLength(300)]
    public string? Address { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
} 