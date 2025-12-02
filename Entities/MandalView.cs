using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaneshFestivalAPI.Entities;

public class MandalView
{
    [Key]
    public int MandalViewId { get; set; }
    
    [Required]
    public int MandalId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string UserIdentifier { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    [ForeignKey(nameof(MandalId))]
    public virtual Mandal Mandal { get; set; } = null!;
} 