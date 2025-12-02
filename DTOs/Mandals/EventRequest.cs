using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.DTOs.Mandals;

public class EventRequest
{
    [Required]
    [MaxLength(200)]
    public string EventName { get; set; } = string.Empty;
    
    [Required]
    public DateTime EventDate { get; set; }
    
    [Required]
    [MaxLength(1000)]
    public string EventDescription { get; set; } = string.Empty;
} 