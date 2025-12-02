using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaneshFestivalAPI.Entities;

public class MandalEvent
{
    [Key]
    public int MandalEventId { get; set; }
    
    [Required]
    public int MandalId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string EventName { get; set; } = string.Empty;
    
    [Required]
    public DateTime EventDate { get; set; }
    
    [Required]
    [MaxLength(1000)]
    public string EventDescription { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    [ForeignKey(nameof(MandalId))]
    public virtual Mandal Mandal { get; set; } = null!;
} 