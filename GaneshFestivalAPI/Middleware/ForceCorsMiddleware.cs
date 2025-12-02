using Microsoft.AspNetCore.Http;

namespace GaneshFestivalAPI.Middleware;

public class ForceCorsMiddleware
{
    private readonly RequestDelegate _next;

    public ForceCorsMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var origin = context.Request.Headers["Origin"].FirstOrDefault();
        
        // Allow the correct frontend domain
        if (origin == "http://ganeshfestival.octazentechnologies.com" || 
            origin == "https://ganeshfestival.octazentechnologies.com" ||
            origin == "http://localhost:3000" ||
            origin == "https://localhost:3000")

        {
            context.Response.Headers.Add("Access-Control-Allow-Origin", origin);
        }
        
        context.Response.Headers.Add("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS, PATCH");
        context.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, Authorization, X-Requested-With, Accept, Origin");
        context.Response.Headers.Add("Access-Control-Allow-Credentials", "true");

        // Handle preflight OPTIONS request
        if (context.Request.Method == "OPTIONS")
        {
            context.Response.StatusCode = 200;
            await context.Response.CompleteAsync();
            return;
        }

        await _next(context);
    }
} 