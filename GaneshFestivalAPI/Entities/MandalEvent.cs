using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaneshFestivalAPI.Entities;

public class MandalEvent
{
    [Key]
    public int EventId { get; set; }
    
    [Required]
    public int MandalId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string EventName { get; set; } = string.Empty;
    
    public DateTime? EventDate { get; set; }
    
    [MaxLength(4000)] // Using MAX for NVARCHAR(MAX)
    public string? EventDescription { get; set; }
    
    // Navigation property
    [ForeignKey("MandalId")]
    public virtual Mandal Mandal { get; set; } = null!;
} 