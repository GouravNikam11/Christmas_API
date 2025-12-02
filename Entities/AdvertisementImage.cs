using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaneshFestivalAPI.Entities;

public class AdvertisementImage
{
    [Key]
    public int AdvertisementImageId { get; set; }
    
    [Required]
    public int AdvertisementId { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string ImagePath { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    [ForeignKey(nameof(AdvertisementId))]
    public virtual Advertisement Advertisement { get; set; } = null!;
} 