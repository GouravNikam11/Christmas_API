using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.Entities;

public class AdminUser
{
    [Key]
    public int AdminId { get; set; }
    
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
} 