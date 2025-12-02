using System.Text;
using FluentValidation;
using GaneshFestivalAPI.Data;
using GaneshFestivalAPI.Helpers;
using GaneshFestivalAPI.Middleware;
using GaneshFestivalAPI.Profiles;
using GaneshFestivalAPI.Services.Implementations;
using GaneshFestivalAPI.Services.Interfaces;
using GaneshFestivalAPI.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using static System.Net.Mime.MediaTypeNames;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
{

});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Ganesh Festival API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    c.TagActionsBy(api =>
    {
        if (api.RelativePath?.StartsWith("api/admin") == true)
            return new[] { "Admin" };
        if (api.RelativePath?.StartsWith("api/advertiser") == true)
            return new[] { "Advertiser" };
        if (api.RelativePath?.StartsWith("api/public") == true)
            return new[] { "Public" };
        return new[] { "Auth" };
    });
});



// Add CORS with comprehensive configuration
builder.Services.AddCors(options =>
{
    // Production policy with specific origins
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins(
                "http://ganeshfestival.octazentechnologies.com",
                "https://ganeshfestival.octazentechnologies.com",
                "http://localhost:3000",
                "https://localhost:3000"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .SetPreflightMaxAge(TimeSpan.FromDays(1));
    });

    // Development policy - allow all
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Entity Framework Core with retry
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)
    )
);

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<MandalCreateRequestValidator>();

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// Authorization
builder.Services.AddAuthorization();

// Memory Cache
builder.Services.AddMemoryCache();

// Register Services
builder.Services.AddScoped<JwtTokenGenerator>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMandalService, MandalService>();
builder.Services.AddScoped<IAdvertisementService, AdvertisementService>();
builder.Services.AddScoped<IViewLikeService, ViewLikeService>();
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();
builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();

// Swagger always visible
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ganesh Festival API v1");
    c.RoutePrefix = string.Empty;
});

//app.UseHttpsRedirection();

// Use CORS early in the pipeline - BEFORE other middleware
var environment = app.Environment.EnvironmentName;
Console.WriteLine($"Current Environment: {environment}");

if (environment.Equals("Development", StringComparison.OrdinalIgnoreCase))
{
    app.UseCors("AllowAll");
    Console.WriteLine("Using AllowAll CORS policy for development");
}
else
{
    app.UseCors("AllowSpecificOrigin");
    Console.WriteLine("Using AllowSpecificOrigin CORS policy for production");
    Console.WriteLine("Allowed origins: http://ganeshfestival.octazentechnologies.com, https://ganeshfestival.octazentechnologies.com");
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Static files for uploads
var uploadRoot = builder.Configuration["UploadRoot"] ?? "uploads";
var uploadPath = Path.Combine(app.Environment.ContentRootPath, uploadRoot);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(uploadPath),
    RequestPath = $"/{uploadRoot}"
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Ensure upload directories exist
Directory.CreateDirectory(Path.Combine(uploadPath, "Mandals"));
Directory.CreateDirectory(Path.Combine(uploadPath, "Advertisements"));


// Add test endpoints
app.MapGet("/api/test-cors", () => new { message = "CORS test successful", timestamp = DateTime.UtcNow })
    .WithName("TestCors");

app.MapDelete("/api/test-delete-simple", () => new { message = "Simple DELETE test successful", timestamp = DateTime.UtcNow })
    .WithName("TestDeleteSimple");

app.Run();


