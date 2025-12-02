using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.Entities;

public class Mandal
{
    [Key]
    public int MandalId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string MandalName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Area { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(200)]
    public string Slug { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<MandalImage> Images { get; set; } = new List<MandalImage>();
    public virtual ICollection<MandalEvent> Events { get; set; } = new List<MandalEvent>();
    public virtual ICollection<MandalLike> Likes { get; set; } = new List<MandalLike>();
    public virtual ICollection<MandalView> Views { get; set; } = new List<MandalView>();
} 