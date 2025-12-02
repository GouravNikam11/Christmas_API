using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GaneshFestivalAPI.Entities;

public class MandalImage
{
    [Key]
    public int ImageId { get; set; }
    
    [Required]
    public int MandalId { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string ImagePath { get; set; } = string.Empty;
    
    public DateTime UploadedDate { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    [ForeignKey("MandalId")]
    public virtual Mandal Mandal { get; set; } = null!;
} 