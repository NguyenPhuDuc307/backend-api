# ASP.NET Core Web API with JWT Authentication Template

A comprehensive ASP.NET Core Web API template featuring JWT authentication, Entity Framework Core, PostgreSQL support, and complete unit testing setup.

## Features

- **ASP.NET Core 9.0** - Latest .NET framework
- **JWT Authentication** - Secure token-based authentication
- **Entity Framework Core** - ORM with PostgreSQL support
- **ASP.NET Core Identity** - User management system
- **Swagger/OpenAPI** - API documentation with JWT authentication support
- **Unit Testing** - Complete test setup with xUnit, Moq, and test utilities
- **Docker Support** - Ready-to-use Docker configuration
- **CORS Configuration** - Cross-origin resource sharing setup

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL](https://www.postgresql.org/download/) (if using PostgreSQL)
- [Docker](https://www.docker.com/get-started) (optional, for containerization)

## Installation

### Using dotnet new (Recommended)

1. Install the template from local source:
```bash
dotnet new install .
```

2. Create a new project:
```bash
dotnet new webapi-jwt -n MyApiProject
```

### With custom parameters:
```bash
dotnet new webapi-jwt -n MyApiProject \
  --ProjectName "MyApiProject" \
  --Namespace "MyApiProject" \
  --DatabaseName "my-api-db" \
  --JwtKey "Your256BitSecretKeyHere!" \
  --JwtIssuer "MyCompany" \
  --JwtAudience "MyApiUsers"
```

### Template Parameters

| Parameter       | Description                         | Default Value                                       | Type   |
| --------------- | ----------------------------------- | --------------------------------------------------- | ------ |
| `ProjectName`   | The name for the project            | `WebApiJWT`                                         | string |
| `Namespace`     | The namespace for the project       | `WebApiJWT`                                         | string |
| `DatabaseName`  | The name of the database            | `webapi-jwt-db`                                     | string |
| `JwtKey`        | JWT secret key (minimum 256 bits)   | `YourSuperSecretKeyThatShouldBeAtLeast256BitsLong!` | string |
| `JwtIssuer`     | JWT issuer                          | `YourIssuer`                                        | string |
| `JwtAudience`   | JWT audience                        | `YourAudience`                                      | string |
| `UsePostgreSQL` | Use PostgreSQL as database provider | `true`                                              | bool   |
| `UseSqlServer`  | Use SQL Server as database provider | `false`                                             | bool   |
| `IncludeTests`  | Include unit test project           | `true`                                              | bool   |
| `IncludeDocker` | Include Docker support              | `true`                                              | bool   |

## Getting Started

1. **Navigate to your project directory:**
```bash
cd MyApiProject
```

2. **Configure your database connection** in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=your-db-name;Username=your-username;Password=your-password"
  }
}
```

3. **Update JWT settings** in `appsettings.json`:
```json
{
  "Jwt": {
    "Key": "YourActualSecretKeyHere",
    "Issuer": "YourCompanyName",
    "Audience": "YourApiUsers",
    "ExpireMinutes": "60"
  }
}
```

4. **Run database migrations:**
```bash
dotnet ef database update
```

5. **Run the application:**
```bash
dotnet run
```

6. **Access Swagger UI:**
   - Navigate to `https://localhost:5001/swagger` (or the URL shown in terminal)

## Project Structure

```
├── Controllers/
│   └── AuthController.cs          # Authentication endpoints
├── Data/
│   └── ApplicationDbContext.cs    # Entity Framework context
├── Dtos/
│   └── AuthDto.cs                # Data transfer objects
├── Models/
│   ├── ApplicationUser.cs        # User entity
│   └── JwtSettings.cs           # JWT configuration model
├── Services/
│   ├── IJwtService.cs           # JWT service interface
│   └── JwtService.cs            # JWT service implementation
├── Properties/
│   └── launchSettings.json      # Launch configuration
├── appsettings.json             # Application configuration
├── appsettings.Development.json # Development configuration
├── Program.cs                   # Application entry point
├── Dockerfile                   # Docker configuration
└── docker-compose.yml          # Docker Compose configuration
```

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login user

## Testing

Run the unit tests:
```bash
dotnet test
```

The template includes comprehensive tests for:
- Authentication controller
- JWT service
- Integration tests with in-memory database

## Docker Support

### Build and run with Docker:
```bash
docker-compose up --build
```

### Or build Docker image manually:
```bash
docker build -t myapi .
docker run -p 5000:8080 myapi
```

## Configuration

### Database Providers

The template supports both PostgreSQL (default) and SQL Server:

**PostgreSQL (default):**
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=mydb;Username=user;Password=pass"
}
```

**SQL Server:**
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=mydb;Trusted_Connection=true;TrustServerCertificate=true"
}
```

### JWT Configuration

Ensure your JWT key is at least 256 bits (32 characters) long:
```json
{
  "Jwt": {
    "Key": "YourSuperSecretKeyThatShouldBeAtLeast256BitsLong!",
    "Issuer": "YourCompany",
    "Audience": "YourApiUsers", 
    "ExpireMinutes": "60"
  }
}
```

## Security Considerations

- **JWT Secret**: Use a strong, unique secret key in production
- **CORS**: Configure CORS properly for production environments
- **HTTPS**: Always use HTTPS in production
- **Database Security**: Use strong database credentials and connection encryption

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## License

This template is available under the MIT License.

## Support

For issues and questions:
- Create an issue in the repository
- Check the documentation
- Review existing issues and discussions