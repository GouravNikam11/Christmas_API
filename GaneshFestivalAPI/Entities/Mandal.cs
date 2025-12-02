using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaneshFestivalAPI.Entities;

public class Mandal
{
    [Key]
    public int MandalId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string MandalName { get; set; } = string.Empty;
    
    [MaxLength(4000)] // Using MAX for NVARCHAR(MAX)
    public string? Description { get; set; }
    
    [MaxLength(300)]
    public string? Address { get; set; }
    
    [MaxLength(150)]
    public string? Area { get; set; }
    
    [MaxLength(50)]
    public string? ContactNumber { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    [Required]
    public int CreatedBy { get; set; }
    
    public bool IsHomeGanesh { get; set; } = false;
    
    // Navigation properties
    [ForeignKey("CreatedBy")]
    public virtual AdminUser CreatedByUser { get; set; } = null!;
    
    public virtual ICollection<MandalImage> Images { get; set; } = new List<MandalImage>();
    public virtual ICollection<MandalEvent> Events { get; set; } = new List<MandalEvent>();
} 