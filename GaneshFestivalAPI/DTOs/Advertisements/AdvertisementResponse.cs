namespace GaneshFestivalAPI.DTOs.Advertisements;

public class AdvertisementResponse
{
    public int AdvertisementId { get; set; }
    public int AdvertiserId { get; set; }
    public string AdvertisementName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public DateTime CreatedDate { get; set; }
    public string AdvertiserName { get; set; } = string.Empty;
    public List<AdvertisementImageResponse> Images { get; set; } = new List<AdvertisementImageResponse>();
}

public class AdvertisementImageResponse
{
    public int ImageId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public DateTime UploadedDate { get; set; }
} 