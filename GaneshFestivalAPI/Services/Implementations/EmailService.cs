using System.Net;
using System.Net.Mail;
using System.Text;
using GaneshFestivalAPI.DTOs.Contact;
using GaneshFestivalAPI.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GaneshFestivalAPI.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _godaddyEmail;
    private readonly string _godaddyPassword;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        
        // Get SMTP configuration from appsettings.json
        _smtpHost = _configuration["Email:GodaddySmtpHost"] ?? "smtpout.secureserver.net";
        _smtpPort = int.TryParse(_configuration["Email:GodaddySmtpPort"], out int port) ? port : 587;
        _godaddyEmail = _configuration["Email:GodaddyEmail"] ?? string.Empty;
        _godaddyPassword = _configuration["Email:GodaddyPassword"] ?? string.Empty;
    }

    public async Task<bool> SendContactFormEmailAsync(ContactFormRequest contactForm)
    {
        try
        {
            if (string.IsNullOrEmpty(_godaddyEmail) || string.IsNullOrEmpty(_godaddyPassword))
            {
                _logger.LogError("GoDaddy email credentials not configured");
                return false;
            }

            using var client = new SmtpClient(_smtpHost, _smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_godaddyEmail, _godaddyPassword),
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_godaddyEmail, "Ganesh Festival Contact Form"),
                Subject = $"New Contact Form Submission - {contactForm.FullName}",
                Body = GenerateHtmlEmailBody(contactForm),
                IsBodyHtml = true
            };

            // Send to business inbox (same as from email)
            mailMessage.To.Add(_godaddyEmail);
            
            // Set reply-to as user's email
            mailMessage.ReplyToList.Add(new MailAddress(contactForm.Email, contactForm.FullName));

            await client.SendMailAsync(mailMessage);

            _logger.LogInformation("Contact form email sent successfully for {FullName} ({Email})", 
                contactForm.FullName, contactForm.Email);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send contact form email for {FullName} ({Email}): {Message}", 
                contactForm.FullName, contactForm.Email, ex.Message);
            return false;
        }
    }

    private string GenerateHtmlEmailBody(ContactFormRequest contactForm)
    {
        var htmlBuilder = new StringBuilder();

        htmlBuilder.AppendLine("<!DOCTYPE html>");
        htmlBuilder.AppendLine("<html>");
        htmlBuilder.AppendLine("<head>");
        htmlBuilder.AppendLine("    <meta charset=\"utf-8\">");
        htmlBuilder.AppendLine("    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
        htmlBuilder.AppendLine("    <title>New Contact Form Submission</title>");
        htmlBuilder.AppendLine("    <style>");
        htmlBuilder.AppendLine("        body { font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }");
        htmlBuilder.AppendLine("        .container { max-width: 600px; margin: 0 auto; background-color: white; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); overflow: hidden; }");
        htmlBuilder.AppendLine("        .header { background-color: #4CAF50; color: white; padding: 20px; text-align: center; }");
        htmlBuilder.AppendLine("        .header h1 { margin: 0; font-size: 24px; }");
        htmlBuilder.AppendLine("        .content { padding: 30px; }");
        htmlBuilder.AppendLine("        .field { margin-bottom: 20px; }");
        htmlBuilder.AppendLine("        .label { font-weight: bold; color: #333; margin-bottom: 5px; display: block; }");
        htmlBuilder.AppendLine("        .value { color: #666; line-height: 1.5; }");
        htmlBuilder.AppendLine("        .message-box { background-color: #f9f9f9; padding: 15px; border-radius: 5px; border-left: 4px solid #4CAF50; }");
        htmlBuilder.AppendLine("        .footer { background-color: #f8f8f8; padding: 20px; text-align: center; color: #666; font-size: 14px; }");
        htmlBuilder.AppendLine("    </style>");
        htmlBuilder.AppendLine("</head>");
        htmlBuilder.AppendLine("<body>");
        htmlBuilder.AppendLine("    <div class=\"container\">");
        htmlBuilder.AppendLine("        <div class=\"header\">");
        htmlBuilder.AppendLine("            <h1>📩 New Contact Form Submission</h1>");
        htmlBuilder.AppendLine("        </div>");
        htmlBuilder.AppendLine("        <div class=\"content\">");
        htmlBuilder.AppendLine("            <div class=\"field\">");
        htmlBuilder.AppendLine("                <div class=\"label\">Full Name:</div>");
        htmlBuilder.AppendLine($"                <div class=\"value\">{WebUtility.HtmlEncode(contactForm.FullName)}</div>");
        htmlBuilder.AppendLine("            </div>");
        htmlBuilder.AppendLine("            <div class=\"field\">");
        htmlBuilder.AppendLine("                <div class=\"label\">Email:</div>");
        htmlBuilder.AppendLine($"                <div class=\"value\">{WebUtility.HtmlEncode(contactForm.Email)}</div>");
        htmlBuilder.AppendLine("            </div>");
        htmlBuilder.AppendLine("            <div class=\"field\">");
        htmlBuilder.AppendLine("                <div class=\"label\">Contact Number:</div>");
        htmlBuilder.AppendLine($"                <div class=\"value\">{WebUtility.HtmlEncode(contactForm.ContactNumber)}</div>");
        htmlBuilder.AppendLine("            </div>");
        htmlBuilder.AppendLine("            <div class=\"field\">");
        htmlBuilder.AppendLine("                <div class=\"label\">Address:</div>");
        htmlBuilder.AppendLine($"                <div class=\"value\">{WebUtility.HtmlEncode(contactForm.Address)}</div>");
        htmlBuilder.AppendLine("            </div>");
        htmlBuilder.AppendLine("            <div class=\"field\">");
        htmlBuilder.AppendLine("                <div class=\"label\">Message:</div>");
        htmlBuilder.AppendLine($"                <div class=\"value message-box\">{WebUtility.HtmlEncode(contactForm.Message)}</div>");
        htmlBuilder.AppendLine("            </div>");
        htmlBuilder.AppendLine("        </div>");
        htmlBuilder.AppendLine("        <div class=\"footer\">");
        htmlBuilder.AppendLine("            <p>This email was sent from the Ganesh Festival website contact form.</p>");
        htmlBuilder.AppendLine("            <p>Reply to this email to respond directly to the sender.</p>");
        htmlBuilder.AppendLine("        </div>");
        htmlBuilder.AppendLine("    </div>");
        htmlBuilder.AppendLine("</body>");
        htmlBuilder.AppendLine("</html>");

        return htmlBuilder.ToString();
    }
} 