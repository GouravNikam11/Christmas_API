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
    
    [MaxLength(300)]
    public string? Address { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    [ForeignKey("AdvertiserId")]
    public virtual Advertiser Advertiser { get; set; } = null!;
    
    public virtual ICollection<AdvertisementImage> Images { get; set; } = new List<AdvertisementImage>();
} 