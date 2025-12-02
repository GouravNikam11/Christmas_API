using GaneshFestivalAPI.DTOs.Contact;

namespace GaneshFestivalAPI.Services.Interfaces;

public interface IEmailService
{
    Task<bool> SendContactFormEmailAsync(ContactFormRequest contactForm);
} 