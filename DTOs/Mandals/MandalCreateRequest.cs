using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.DTOs.Mandals;

public class MandalCreateRequest
{
    [Required]
    [MinLength(3)]
    [MaxLength(200)]
    public string MandalName { get; set; } = string.Empty;
    
    [Required]
    [MinLength(2)]
    [MaxLength(100)]
    public string Area { get; set; } = string.Empty;
    
    [Required]
    [MinLength(10)]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    [MinLength(10)]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
    
    public List<EventRequest>? Events { get; set; }
} 