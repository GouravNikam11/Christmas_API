namespace GaneshFestivalAPI.DTOs.Mandals;

public class MandalResponse
{
    public int MandalId { get; set; }
    public string MandalName { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int ViewCount { get; set; }
    public int LikeCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<MandalImageResponse> Images { get; set; } = new List<MandalImageResponse>();
    public List<MandalEventResponse> Events { get; set; } = new List<MandalEventResponse>();
}

public class MandalImageResponse
{
    public int ImageId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class MandalEventResponse
{
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string EventDescription { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
} 