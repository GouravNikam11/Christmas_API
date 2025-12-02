using System.ComponentModel.DataAnnotations;

namespace GaneshFestivalAPI.DTOs.Mandals;

public class MandalCreateRequest
{
    [Required]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Mandal name must be between 2 and 200 characters")]
    public string MandalName { get; set; } = string.Empty;
    
    [StringLength(4000, ErrorMessage = "Description cannot exceed 4000 characters")]
    public string? Description { get; set; }
    
    [StringLength(300, ErrorMessage = "Address cannot exceed 300 characters")]
    public string? Address { get; set; }
    
    [StringLength(150, ErrorMessage = "Area cannot exceed 150 characters")]
    public string? Area { get; set; }
    
    [StringLength(50, ErrorMessage = "Contact number cannot exceed 50 characters")]
    public string? ContactNumber { get; set; }
    
    [Required]
    public int CreatedBy { get; set; }
    
    public bool IsHomeGanesh { get; set; } = false;
    
    public List<MandalEventRequest>? Events { get; set; }
}

public class MandalEventRequest
{
    public int? MandalEventId { get; set; }
    [Required]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Event name must be between 2 and 200 characters")]
    public string EventName { get; set; } = string.Empty;
    
    public DateTime? EventDate { get; set; }
    
    [StringLength(4000, ErrorMessage = "Event description cannot exceed 4000 characters")]
    public string? EventDescription { get; set; }
} 