using GaneshFestivalAPI.DTOs.Contact;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaneshFestivalAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IEmailService _emailService;
    private readonly ILogger<ContactController> _logger;

    public ContactController(IEmailService emailService, ILogger<ContactController> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendContactForm([FromBody] ContactFormRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .SelectMany(x => x.Value?.Errors.Select(e => e.ErrorMessage) ?? Enumerable.Empty<string>())
                    .ToList();

                return BadRequest(new
                {
                    success = false,
                    error = "Validation failed",
                    details = errors
                });
            }

            _logger.LogInformation("Received contact form submission from {FullName} ({Email})", 
                request.FullName, request.Email);

            var emailSent = await _emailService.SendContactFormEmailAsync(request);

            if (emailSent)
            {
                _logger.LogInformation("Contact form email sent successfully for {FullName}", request.FullName);
                
                return Ok(new
                {
                    success = true,
                    message = "Email sent successfully"
                });
            }
            else
            {
                _logger.LogError("Failed to send contact form email for {FullName}", request.FullName);
                
                return StatusCode(500, new
                {
                    success = false,
                    error = "Failed to send email. Please try again later."
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while processing contact form from {FullName}: {Message}", 
                request.FullName, ex.Message);
            
            return StatusCode(500, new
            {
                success = false,
                error = "An unexpected error occurred. Please try again later."
            });
        }
    }
} 