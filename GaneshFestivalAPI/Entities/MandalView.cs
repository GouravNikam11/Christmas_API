using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaneshFestivalAPI.Entities;

public class MandalView
{
    [Key]
    public int ViewId { get; set; }
    
    [Required]
    public int MandalId { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string UserIdentifier { get; set; } = string.Empty;
    
    public DateTime ViewedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    [ForeignKey("MandalId")]
    public virtual Mandal Mandal { get; set; } = null!;
} 