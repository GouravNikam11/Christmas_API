using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.DTOs.Advertisements;

public class AdvertisementUpdateRequest
{
    [MinLength(3)]
    [MaxLength(200)]
    public string? AdvertisementName { get; set; }
    
    [MinLength(10)]
    [MaxLength(500)]
    public string? Address { get; set; }
} 