namespace GaneshFestivalAPI.DTOs.Advertisements;

public class AdvertisementResponse
{
    public int AdvertisementId { get; set; }
    public string AdvertisementName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<AdvertisementImageResponse> Images { get; set; } = new List<AdvertisementImageResponse>();
}

public class AdvertisementImageResponse
{
    public int ImageId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
} 