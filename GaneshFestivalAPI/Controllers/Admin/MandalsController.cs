using GaneshFestivalAPI.DTOs.Mandals;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaneshFestivalAPI.Controllers.Admin;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = "Admin")]
public class MandalsController : ControllerBase
{
    private readonly IMandalService _mandalService;

    public MandalsController(IMandalService mandalService)
    {
        _mandalService = mandalService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateMandal([FromForm] MandalCreateRequest request, [FromForm] IFormFile[] images)
    {
        try
        {
            var result = await _mandalService.CreateMandalAsync(request, images);
            return CreatedAtAction(nameof(GetMandal), new { id = result.MandalId }, result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMandal(int id)
    {
        var mandal = await _mandalService.GetMandalByIdAsync(id);
        if (mandal == null)
            return NotFound();

        return Ok(mandal);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMandal(int id, [FromBody] MandalUpdateRequest request)
    {
        try
        {
            if (request == null)
                return BadRequest(new { message = "Update request cannot be null" });

            var result = await _mandalService.UpdateMandalAsync(id, request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An unexpected error occurred while updating the mandal" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMandal(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid mandal ID" });

            var result = await _mandalService.DeleteMandalAsync(id);
            if (!result)
                return NotFound(new { message = "Mandal not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An unexpected error occurred while deleting the mandal" });
        }
    }

    [HttpPost("{id}/images")]
    public async Task<IActionResult> AddImages(int id, [FromForm] IFormFile[] images)
    {
        try
        {
            var imagePaths = await _mandalService.AddImagesToMandalAsync(id, images);
            return Ok(new { imagePaths });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    //[HttpDelete("{mandalId}/images/{imageId}")]
    //public async Task<IActionResult> DeleteImage(int mandalId, int imageId)
    //{
    //    var result = await _mandalService.DeleteMandalImageAsync(mandalId, imageId);
    //    if (!result)
    //        return NotFound();

    //    return NoContent();
    //}

    [HttpDelete("{mandalId}/images/{imageId}")]
    public async Task<IActionResult> DeleteImage(int mandalId, int imageId)
    {
        var result = await _mandalService.DeleteMandalImageAsync(mandalId, imageId);
        if (!result)
            return NotFound(new { message = "Image not found" });

        return Ok(new { message = "Image deleted successfully" });
    }

    [HttpGet]
    public async Task<IActionResult> GetMandals([FromQuery] string? search, [FromQuery] string? area, 
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (mandals, totalCount) = await _mandalService.GetAllMandalsAsync(search, area, page, pageSize);
        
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
} 