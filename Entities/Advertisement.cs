using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaneshFestivalAPI.Entities;

public class Advertisement
{
    [Key]
    public int AdvertisementId { get; set; }
    
    [Required]
    public int AdvertiserId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string AdvertisementName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(200)]
    public string Slug { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    [ForeignKey(nameof(AdvertiserId))]
    public virtual Advertiser Advertiser { get; set; } = null!;
    public virtual ICollection<AdvertisementImage> Images { get; set; } = new List<AdvertisementImage>();
} 