namespace GaneshFestivalAPI.DTOs.Mandals;

public class MandalResponse
{
    public int MandalId { get; set; }
    public string MandalName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? Area { get; set; }
    public string? ContactNumber { get; set; }
    public DateTime CreatedDate { get; set; }
    public int CreatedBy { get; set; }
    public string CreatedByAdminName { get; set; } = string.Empty;
    public bool IsHomeGanesh { get; set; }
    public List<MandalImageResponse> Images { get; set; } = new List<MandalImageResponse>();
    public List<MandalEventResponse> Events { get; set; } = new List<MandalEventResponse>();
    public int LikeCount { get; set; }
    public int ViewCount { get; set; }
}

public class MandalImageResponse
{
    public int ImageId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public DateTime UploadedDate { get; set; }
}

public class MandalEventResponse
{
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateTime? EventDate { get; set; }
    public string? EventDescription { get; set; }
} 