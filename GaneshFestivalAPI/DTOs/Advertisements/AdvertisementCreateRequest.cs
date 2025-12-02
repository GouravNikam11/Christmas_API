using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.DTOs.Advertisements;

public class AdvertisementCreateRequest
{
    [Required]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Advertisement name must be between 2 and 200 characters")]
    public string AdvertisementName { get; set; } = string.Empty;
    
    [StringLength(300, ErrorMessage = "Address cannot exceed 300 characters")]
    public string? Address { get; set; }
} 