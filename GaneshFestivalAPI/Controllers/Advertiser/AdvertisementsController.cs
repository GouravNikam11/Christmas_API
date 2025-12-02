using GaneshFestivalAPI.DTOs.Advertisements;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GaneshFestivalAPI.Controllers.Advertiser;

[ApiController]
[Route("api/advertiser/[controller]")]
[Authorize(Roles = "Advertiser")]
public class AdvertisementsController : ControllerBase
{
    private readonly IAdvertisementService _advertisementService;

    public AdvertisementsController(IAdvertisementService advertisementService)
    {
        _advertisementService = advertisementService;
    }

    private int GetAdvertiserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdClaim, out int advertiserId))
            return advertiserId;
        
        throw new UnauthorizedAccessException("Invalid advertiser ID");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAdvertisement([FromForm] AdvertisementCreateRequest request, [FromForm] IFormFile[] images)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var result = await _advertisementService.CreateAdvertisementAsync(request, images, advertiserId);
            return CreatedAtAction(nameof(GetAdvertisement), new { id = result.AdvertisementId }, result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAdvertisement(int id)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var advertisement = await _advertisementService.GetAdvertisementByIdAsync(id, advertiserId);
            if (advertisement == null)
                return NotFound();

            return Ok(advertisement);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAdvertisement(int id, [FromBody] AdvertisementUpdateRequest request)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var result = await _advertisementService.UpdateAdvertisementAsync(id, request, advertiserId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAdvertisement(int id)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var result = await _advertisementService.DeleteAdvertisementAsync(id, advertiserId);
            if (!result)
                return NotFound();

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPost("{id}/images")]
    public async Task<IActionResult> AddImages(int id, [FromForm] IFormFile[] images)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var imagePaths = await _advertisementService.AddImagesToAdvertisementAsync(id, images, advertiserId);
            return Ok(new { imagePaths });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{advertisementId}/images/{imageId}")]
    public async Task<IActionResult> DeleteImage(int advertisementId, int imageId)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var result = await _advertisementService.DeleteAdvertisementImageAsync(advertisementId, imageId, advertiserId);
            if (!result)
                return NotFound();

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAdvertisements([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var advertiserId = GetAdvertiserId();
            var (advertisements, totalCount) = await _advertisementService.GetAdvertisementsAsync(advertiserId, page, pageSize);
            
            return Ok(new
            {
                advertisements,
                totalCount,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }
} 