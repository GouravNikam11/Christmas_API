using GaneshFestivalAPI.DTOs.Mandals;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaneshFestivalAPI.Controllers.Public;

[ApiController]
[Route("api/public/[controller]")]
[AllowAnonymous]
public class PublicMandalsController : ControllerBase
{
    private readonly IMandalService _mandalService;
    private readonly IViewLikeService _viewLikeService;
    private readonly IAdvertisementService _advertisementService;

    public PublicMandalsController(IMandalService mandalService, IViewLikeService viewLikeService, IAdvertisementService advertisementService)
    {
        _mandalService = mandalService;
        _viewLikeService = viewLikeService;
        _advertisementService = advertisementService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMandals([FromQuery] string? search, [FromQuery] string? area, 
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (mandals, totalCount) = await _mandalService.GetMandalsAsync(search, area, page, pageSize);
        
        return Ok(new
        {
            mandals,
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMandal(int id, [FromQuery] string userIdentifier)
    {
        var mandal = await _mandalService.GetMandalByIdAsync(id);
        if (mandal == null)
            return NotFound();

        // Record view if userIdentifier is provided
        if (!string.IsNullOrEmpty(userIdentifier))
        {
            await _viewLikeService.RecordViewAsync(id, userIdentifier);
        }

        return Ok(mandal);
    }

    [HttpPost("{id}/like")]
    public async Task<IActionResult> ToggleLike(int id, [FromQuery] string userIdentifier)
    {
        if (string.IsNullOrEmpty(userIdentifier))
            return BadRequest(new { message = "userIdentifier is required" });

        var isLiked = await _viewLikeService.ToggleLikeAsync(id, userIdentifier);
        var likeCount = await _viewLikeService.GetLikeCountAsync(id);

        return Ok(new { isLiked, likeCount });
    }

    [HttpGet("{id}/stats")]
    public async Task<IActionResult> GetMandalStats(int id)
    {
        var likeCount = await _viewLikeService.GetLikeCountAsync(id);
        var viewCount = await _viewLikeService.GetViewCountAsync(id);

        return Ok(new { likeCount, viewCount });
    }

    [HttpGet("advertisements")]
    public async Task<IActionResult> GetAdvertisementImages()
    {
        var images = await _advertisementService.GetTopAdvertisementImagesAsync();
        return Ok(new { images });
    }


    [HttpGet("getalladvertisements")]
    public async Task<ActionResult<List<object>>> GetAllAdvertisements()
    {
        try
        {
            var advertisements = await _advertisementService.GetAllAdvertisementsWithImagesAsync();
            return Ok(advertisements);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to retrieve advertisements", error = ex.Message });
        }
    }

    [HttpGet("homeganesh")]
    public async Task<IActionResult> GetAllHomeGanesh([FromQuery] string? search, [FromQuery] string? area, 
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var (mandals, totalCount) = await _mandalService.GetAllHomeGaneshMandalsAsync(search, area, page, pageSize);
            
            return Ok(new
            {
                mandals,
                totalCount,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                search,
                area
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to retrieve home Ganesh mandals", error = ex.Message });
        }
    }
} 