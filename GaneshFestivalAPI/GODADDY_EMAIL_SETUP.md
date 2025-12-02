# GoDaddy Email Setup Guide for Contact Form API

## Overview
This guide explains how to configure your GoDaddy email account to work with the Contact Form API in your Ganesh Festival Web API project.

## Prerequisites
- GoDaddy hosting account with email service
- Access to your GoDaddy email credentials
- .NET 7 Web API project

## Step 1: Get GoDaddy Email Credentials

### 1.1 Access GoDaddy Email Settings
1. Log in to your GoDaddy account
2. Go to "My Products" → "Web Hosting"
3. Click "Manage" next to your hosting plan
4. Look for "Email" or "Email Accounts" section

### 1.2 Create or Use Existing Email Account
1. If you don't have an email account, create one
2. Note down the email address (e.g., `contact@yourdomain.com`)
3. Set or reset the password for the email account

### 1.3 Get SMTP Settings
- **SMTP Host**: `smtpout.secureserver.net`
- **SMTP Port**: `587`
- **Security**: `TLS/SSL`
- **Authentication**: Required

## Step 2: Update appsettings.json

### 2.1 Locate Configuration File
Find your `appsettings.json` file in the project root.

### 2.2 Add Email Configuration
```json
{
  "Email": {
    "GodaddySmtpHost": "smtpout.secureserver.net",
    "GodaddySmtpPort": 587,
    "GodaddyEmail": "your-email@yourdomain.com",
    "GodaddyPassword": "your-email-password"
  }
}
```

### 2.3 Replace Placeholder Values
- `your-email@yourdomain.com` → Your actual GoDaddy email address
- `your-email-password` → Your actual email password

## Step 3: Test the Configuration

### 3.1 Run the API
1. Build and run your project
2. Ensure the API is accessible at your configured URL

### 3.2 Test with Postman or HTTP Client
Use the provided `TestContactAPI.http` file or send a POST request to:
```
POST /api/contact/send
Content-Type: application/json

{
  "fullName": "Test User",
  "email": "test@example.com",
  "contactNumber": "+91-9876543210",
  "address": "Test Address",
  "message": "This is a test message."
}
```

### 3.3 Expected Response
```json
{
  "success": true,
  "message": "Email sent successfully"
}
```

## Step 4: Troubleshooting Common Issues

### 4.1 Authentication Failed
**Symptoms**: `535 Authentication failed` error
**Solutions**:
- Verify email and password are correct
- Ensure the email account is active
- Check if 2FA is enabled (may require app-specific password)

### 4.2 Connection Timeout
**Symptoms**: Connection timeout or connection refused
**Solutions**:
- Verify SMTP host: `smtpout.secureserver.net`
- Check SMTP port: `587`
- Ensure firewall allows outbound connections on port 587
- Verify SSL/TLS is enabled

### 4.3 Email Not Received
**Symptoms**: API returns success but no email received
**Solutions**:
- Check spam/junk folder
- Verify sender email matches GoDaddy email
- Check GoDaddy email account settings
- Ensure email account has sufficient storage

## Step 5: Security Considerations

### 5.1 Environment Variables (Recommended for Production)
Instead of storing credentials in `appsettings.json`, use environment variables:

```bash
# Windows
set Email__GodaddyEmail=your-email@yourdomain.com
set Email__GodaddyPassword=your-email-password

# Linux/Mac
export Email__GodaddyEmail=your-email@yourdomain.com
export Email__GodaddyPassword=your-email-password
```

### 5.2 Azure Key Vault (Azure Hosting)
If hosting on Azure, consider using Azure Key Vault for secure credential storage.

### 5.3 User Secrets (Development)
For development, use .NET User Secrets:
```bash
dotnet user-secrets set "Email:GodaddyEmail" "your-email@yourdomain.com"
dotnet user-secrets set "Email:GodaddyPassword" "your-email-password"
```

## Step 6: Production Deployment

### 6.1 Update Configuration
Ensure your production environment has the correct email credentials.

### 6.2 Test in Production
Send a test email from your production environment to verify everything works.

### 6.3 Monitor Logs
Check application logs for any email-related errors or issues.

## Step 7: Email Template Customization

### 7.1 Modify HTML Template
The email template is defined in `EmailService.cs` in the `GenerateHtmlEmailBody` method.

### 7.2 Customize Styles
Modify the CSS styles in the HTML template to match your brand colors and design.

### 7.3 Add Company Logo
Consider adding your company logo to the email header for branding.

## Support

### GoDaddy Support
- **Phone**: 1-866-938-1119
- **Live Chat**: Available on GoDaddy website
- **Knowledge Base**: help.godaddy.com

### API Support
- Check application logs for detailed error messages
- Verify all configuration values are correct
- Test with simple email content first

## Notes
- GoDaddy SMTP settings may vary slightly between hosting plans
- Some hosting plans may have email sending limits
- Consider implementing rate limiting for the contact form endpoint
- Monitor email delivery success rates in production 