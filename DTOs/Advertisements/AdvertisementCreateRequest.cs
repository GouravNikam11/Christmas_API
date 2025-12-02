using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.DTOs.Advertisements;

public class AdvertisementCreateRequest
{
    [Required]
    [MinLength(3)]
    [MaxLength(200)]
    public string AdvertisementName { get; set; } = string.Empty;
    
    [Required]
    [MinLength(10)]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;
} 