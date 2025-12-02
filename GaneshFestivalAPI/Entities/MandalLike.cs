using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaneshFestivalAPI.Entities;

public class MandalLike
{
    [Key]
    public int LikeId { get; set; }
    
    [Required]
    public int MandalId { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string UserIdentifier { get; set; } = string.Empty;
    
    public DateTime LikedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    [ForeignKey("MandalId")]
    public virtual Mandal Mandal { get; set; } = null!;
} 