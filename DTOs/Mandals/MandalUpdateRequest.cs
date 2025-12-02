using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.DTOs.Mandals;

public class MandalUpdateRequest
{
    [MinLength(3)]
    [MaxLength(200)]
    public string? MandalName { get; set; }
    
    [MinLength(2)]
    [MaxLength(100)]
    public string? Area { get; set; }
    
    [MinLength(10)]
    [MaxLength(500)]
    public string? Address { get; set; }
    
    [MinLength(10)]
    [MaxLength(2000)]
    public string? Description { get; set; }
} 