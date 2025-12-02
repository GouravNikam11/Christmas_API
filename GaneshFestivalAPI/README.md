# Ganesh Festival API

A production-ready .NET 8 Web API for managing Ganesh Festival mandals and advertisements.

## Features

- **Authentication**: JWT-based authentication with Admin and Advertiser roles
- **Mandal Management**: CRUD operations for Ganesh Festival mandals with images and events
- **Advertisement Management**: CRUD operations for advertisements with images
- **File Upload**: Secure image upload with validation and organization
- **Public API**: Anonymous access to view mandals and interact with likes/views
- **Genuine Analytics**: Unique view and like tracking per user identifier

## Tech Stack

- .NET 8 Web API
- Entity Framework Core (SQL Server)
- FluentValidation for request validation
- AutoMapper for DTO mapping
- Swashbuckle (Swagger)
- JWT Authentication
- BCrypt for password hashing
- Memory caching

## Prerequisites

- .NET 8 SDK
- SQL Server (Local or Azure)
- Visual Studio 2022 or VS Code

## Setup Instructions

### 1. Database Setup

1. Create a SQL Server database named `GaneshFestivalDB`
2. Update the connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=GaneshFestivalDB;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
   }
   ```

### 2. JWT Configuration

Update the JWT settings in `appsettings.json`:
```json
"Jwt": {
  "Issuer": "GaneshFestivalAPI",
  "Audience": "GaneshFestivalClient",
  "Key": "YOUR_LONG_RANDOM_SECRET_KEY_HERE_MAKE_IT_AT_LEAST_32_CHARACTERS_LONG",
  "ExpiryMinutes": 120
}
```

### 3. Database Migration

Run the following commands in the project directory:

```bash
# Install EF Core tools (if not already installed)
dotnet tool install --global dotnet-ef

# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration to database
dotnet ef database update
```

### 4. Seed Data (Optional)

You can add some initial data to test the API:

```sql
-- Add an admin user (password: admin123)
INSERT INTO AdminUsers (Email, Name, PasswordHash, CreatedAt)
VALUES ('admin@ganeshfestival.com', 'Admin User', '$2a$11$YourHashedPasswordHere', GETUTCDATE());

-- Add an advertiser user (password: advertiser123)
INSERT INTO Advertisers (Email, Name, PasswordHash, CreatedAt)
VALUES ('advertiser@ganeshfestival.com', 'Advertiser User', '$2a$11$YourHashedPasswordHere', GETUTCDATE());
```

### 5. Run the Application

```bash
dotnet run
```

The API will be available at `https://localhost:7001` (or the configured port).

## API Endpoints

### Authentication
- `POST /api/auth/admin/login` - Admin login
- `POST /api/auth/advertiser/login` - Advertiser login

### Admin Endpoints (Requires Admin Role)
- `POST /api/admin/mandals` - Create mandal with images
- `GET /api/admin/mandals` - Get paginated mandals with filters
- `GET /api/admin/mandals/{id}` - Get mandal by ID
- `PUT /api/admin/mandals/{id}` - Update mandal
- `DELETE /api/admin/mandals/{id}` - Delete mandal
- `POST /api/admin/mandals/{id}/images` - Add images to mandal
- `DELETE /api/admin/mandals/{id}/images/{imageId}` - Delete mandal image

### Advertiser Endpoints (Requires Advertiser Role)
- `POST /api/advertiser/ads` - Create advertisement with images
- `GET /api/advertiser/ads` - Get paginated advertisements
- `GET /api/advertiser/ads/{id}` - Get advertisement by ID
- `PUT /api/advertiser/ads/{id}` - Update advertisement
- `DELETE /api/advertiser/ads/{id}` - Delete advertisement
- `POST /api/advertiser/ads/{id}/images` - Add images to advertisement
- `DELETE /api/advertiser/ads/{id}/images/{imageId}` - Delete advertisement image

### Public Endpoints (No Authentication Required)
- `GET /api/public/mandals` - Get paginated mandals for public view
- `GET /api/public/mandals/{id}` - Get mandal details (records view)
- `POST /api/public/mandals/{id}/like` - Toggle like on mandal
- `GET /api/public/ads/top` - Get top advertisement images

## File Upload

### Supported Formats
- Images: `.jpg`, `.jpeg`, `.png`, `.webp`
- Maximum file size: 10 MB per file

### File Organization
- Mandal images: `/uploads/Mandals/{mandal-slug}/`
- Advertisement images: `/uploads/Advertisements/{advertisement-slug}/`

### Security Features
- File type validation
- File size limits
- Sanitized filenames
- Unique file naming to prevent conflicts

## Authentication

### JWT Token Structure
```json
{
  "sub": "userId",
  "role": "Admin|Advertiser",
  "name": "User Name",
  "email": "user@example.com",
  "exp": "expiration_timestamp"
}
```

### Usage
Include the JWT token in the Authorization header:
```
Authorization: Bearer <your_jwt_token>
```

## User Identifier for Public Features

For genuine view and like tracking, clients should:
1. Generate a unique identifier (GUID) on first visit
2. Store it in localStorage
3. Send it in the `User-Identifier` header for public endpoints

Example:
```javascript
// Generate and store user identifier
if (!localStorage.getItem('userIdentifier')) {
    localStorage.setItem('userIdentifier', crypto.randomUUID());
}

// Use in API calls
const userIdentifier = localStorage.getItem('userIdentifier');
fetch('/api/public/mandals/1', {
    headers: {
        'User-Identifier': userIdentifier
    }
});
```

## Swagger Documentation

Access the interactive API documentation at the root URL when running in development mode. The endpoints are grouped by:
- **Auth**: Authentication endpoints
- **Admin**: Admin-only endpoints
- **Advertiser**: Advertiser-only endpoints
- **Public**: Public endpoints

## Error Handling

The API includes comprehensive error handling:
- Validation errors with detailed messages
- Authentication/authorization errors
- File upload validation
- Database constraint violations
- Global exception handling with appropriate HTTP status codes

## Security Considerations

- Passwords are hashed using BCrypt
- JWT tokens have configurable expiration
- File uploads are validated for type and size
- Role-based authorization on all protected endpoints
- Input validation using FluentValidation
- SQL injection protection through Entity Framework Core

## Development

### Project Structure
```
GaneshFestivalAPI/
├── Controllers/          # API controllers
├── Data/                # Database context
├── DTOs/                # Data transfer objects
├── Entities/            # Database entities
├── Helpers/             # Utility classes
├── Middleware/          # Custom middleware
├── Profiles/            # AutoMapper profiles
├── Services/            # Business logic
├── Validators/          # FluentValidation rules
└── uploads/             # File storage
```

### Adding New Features

1. Create entity in `Entities/` folder
2. Add DbSet to `AppDbContext`
3. Create DTOs in `DTOs/` folder
4. Add AutoMapper mappings in `Profiles/MappingProfile.cs`
5. Create service interface and implementation
6. Add controller endpoints
7. Add validation rules if needed
8. Update database with migration

## License

This project is licensed under the MIT License. 