using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.Entities;

public class Advertiser
{
    [Key]
    public int AdvertiserId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string PasswordHash { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    
    // Navigation property
    public virtual ICollection<Advertisement> Advertisements { get; set; } = new List<Advertisement>();
} 