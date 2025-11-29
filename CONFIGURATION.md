# Configuration Guide

## Overview
This guide explains how to configure the Todo App for different environments and scenarios.

## appsettings.json

### Structure
```json
{
  "Logging": {
    "LogLevel": {
 "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Jwt": {
    "SecretKey": "your-super-secret-key-that-is-long-enough-for-hs256-algorithm-minimum-32-chars",
    "Issuer": "TodoApp",
    "Audience": "TodoAppUsers",
    "ExpiryMinutes": 60
  }
}
```

### Configuration Options

#### Logging
- **LogLevel.Default**: Sets the default logging level
  - `Debug`: All messages including debug information
  - `Information`: General information messages
  - `Warning`: Warning messages only
  - `Error`: Error messages only
  - `Critical`: Critical errors only

- **LogLevel.Microsoft.AspNetCore**: Sets logging level for ASP.NET Core framework
  - Usually set to `Warning` to reduce noise in logs

#### AllowedHosts
- **Value**: `*` (allow all hosts) or specific domain names
- For production, specify your actual domain names for security

#### JWT Configuration
- **SecretKey**: 
  - Must be at least 32 characters for HS256
  - Should be complex and random
  - Never share or commit to version control
  - Generate using: `openssl rand -base64 32`
  
- **Issuer**: 
  - Identifies who issued the token
  - Default: `TodoApp`
  - Should match between server and client validation

- **Audience**:
  - Identifies who the token is for
  - Default: `TodoAppUsers`
  - Should match between server and client validation

- **ExpiryMinutes**:
  - Token expiration time in minutes
  - Default: `60` (1 hour)
  - Shorter duration = more secure but requires frequent re-login
  - Longer duration = more convenient but less secure

## Environment-Specific Configuration

### Development (appsettings.Development.json)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  },
  "AllowedHosts": "*",
  "Jwt": {
    "SecretKey": "dev-secret-key-for-testing-purposes-only-minimum-32-characters",
    "Issuer": "TodoApp",
    "Audience": "TodoAppUsers",
 "ExpiryMinutes": 1440
  }
}
```

**Characteristics:**
- More verbose logging (Debug level)
- Longer token expiration (24 hours) for easier testing
- Less strict JWT validation

### Production (appsettings.Production.json)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "yourdomain.com,www.yourdomain.com",
  "Jwt": {
    "SecretKey": "your-production-secret-key-must-be-complex-and-secure-minimum-32-characters",
"Issuer": "TodoApp",
    "Audience": "TodoAppUsers",
    "ExpiryMinutes": 30
  }
}
```

**Characteristics:**
- Minimal logging (Warning level)
- Shorter token expiration (30 minutes)
- Specific allowed hosts for security
- Production-grade JWT secret

### Staging (appsettings.Staging.json)
```json
{
  "Logging": {
    "LogLevel": {
 "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "staging.yourdomain.com",
  "Jwt": {
  "SecretKey": "your-staging-secret-key-minimum-32-characters-for-testing",
    "Issuer": "TodoApp",
    "Audience": "TodoAppUsers",
    "ExpiryMinutes": 60
  }
}
```

## Environment Variables

### Setting Environment Variables

#### Windows (Command Prompt)
```cmd
set ASPNETCORE_ENVIRONMENT=Production
set Jwt__SecretKey=your-secret-key-here
set Jwt__ExpiryMinutes=30
```

#### Windows (PowerShell)
```powershell
$env:ASPNETCORE_ENVIRONMENT="Production"
$env:Jwt__SecretKey="your-secret-key-here"
$env:Jwt__ExpiryMinutes="30"
```

#### Linux/Mac (Bash)
```bash
export ASPNETCORE_ENVIRONMENT=Production
export Jwt__SecretKey=your-secret-key-here
export Jwt__ExpiryMinutes=30
```

### Using Environment Variables in Code
Environment variables override configuration file settings. The `__` (double underscore) represents nested JSON levels.

Example: `Jwt__SecretKey` maps to `Jwt:SecretKey` in JSON

## User Secrets (Development)

### Initialize User Secrets
```bash
dotnet user-secrets init
```

### Set Secrets
```bash
dotnet user-secrets set "Jwt:SecretKey" "your-dev-secret-key-minimum-32-characters"
dotnet user-secrets set "Jwt:ExpiryMinutes" "1440"
```

### List Secrets
```bash
dotnet user-secrets list
```

### View Secrets Location
```bash
dotnet user-secrets path
```

### Clear Secrets
```bash
dotnet user-secrets clear
```

## Database Configuration

### In-Memory Database (Default)
Already configured in `Program.cs`:
```csharp
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseInMemoryDatabase("TodoDb"));
```

**Advantages:**
- No external dependencies
- Fast for development/testing
- Data is reset on application restart

**Disadvantages:**
- Data loss on application restart
- Not suitable for production

### SQL Server

#### 1. Install Entity Framework Core SQL Server Provider
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

#### 2. Update Program.cs
```csharp
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlServer(
        configuration.GetConnectionString("DefaultConnection") ?? 
        throw new InvalidOperationException("Connection string 'DefaultConnection' not found.")));
```

#### 3. Add Connection String to appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TodoDb;Trusted_Connection=true;"
  }
}
```

#### 4. Create and Apply Migrations
```bash
# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migrations to database
dotnet ef database update
```

### PostgreSQL

#### 1. Install Entity Framework Core PostgreSQL Provider
```bash
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

#### 2. Update Program.cs
```csharp
builder.Services.AddDbContext<TodoDbContext>(options =>
 options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
```

#### 3. Add Connection String to appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=tododb;Username=postgres;Password=yourpassword"
  }
}
```

#### 4. Create and Apply Migrations
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## CORS Configuration

### Current Configuration (Development-Friendly)
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
   .AllowAnyHeader();
    });
});
```

### Production Configuration (Restrictive)
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("ProductionPolicy", policy =>
    {
     policy.WithOrigins(
       "https://yourdomain.com",
       "https://www.yourdomain.com")
            .AllowAnyMethod()
       .AllowAnyHeader()
            .AllowCredentials();
    });
});

// In middleware
app.UseCors("ProductionPolicy");
```

### CORS Configuration File
Add to appsettings.json:
```json
{
  "Cors": {
    "AllowedOrigins": [
      "https://yourdomain.com",
  "https://www.yourdomain.com"
    ],
    "AllowedMethods": ["GET", "POST", "PUT", "DELETE", "PATCH"],
    "AllowedHeaders": ["*"],
    "AllowCredentials": true
  }
}
```

Then update Program.cs:
```csharp
var corsOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? new string[] { "*" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("ConfiguredPolicy", policy =>
    {
        policy.WithOrigins(corsOrigins)
   .AllowAnyMethod()
      .AllowAnyHeader();
    });
});
```

## Logging Configuration

### Detailed Logging Configuration
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information",
      "Microsoft.AspNetCore.Authentication": "Debug"
    },
"Console": {
   "IncludeScopes": true,
      "TimestampFormat": "yyyy-MM-dd HH:mm:ss "
    }
  }
}
```

### Serilog Integration (Optional)
For more advanced logging:

1. Install Serilog packages:
   ```bash
   dotnet add package Serilog
   dotnet add package Serilog.AspNetCore
   dotnet add package Serilog.Sinks.Console
   dotnet add package Serilog.Sinks.File
   ```

2. Configure in appsettings.json:
   ```json
   {
     "Serilog": {
       "MinimumLevel": "Information",
       "WriteTo": [
         { "Name": "Console" },
         {
       "Name": "File",
           "Args": {
     "path": "logs/log-.txt",
         "rollingInterval": "Day"
           }
   }
       ]
     }
   }
   ```

3. Update Program.cs:
   ```csharp
   builder.Host.UseSerilog();
   ```

## Application Settings Summary

| Setting | Development | Staging | Production |
|---------|-------------|---------|-----------|
| Environment | Development | Staging | Production |
| Logging Level | Debug | Information | Warning |
| JWT Expiry | 24 hours | 1 hour | 30 mins |
| CORS | Allow All | Specific | Specific |
| Database | In-Memory | SQL Server | SQL Server |
| Secret Key | Development | Staging | Production |

## Security Checklist

- [ ] Change JWT secret key (minimum 32 characters)
- [ ] Set ASPNETCORE_ENVIRONMENT to Production
- [ ] Configure CORS to specific domains only
- [ ] Use HTTPS in production
- [ ] Set appropriate logging levels
- [ ] Use secrets management (Azure Key Vault, HashiCorp Vault)
- [ ] Enable SQL Server encryption (if using)
- [ ] Set up database backups
- [ ] Monitor application logs
- [ ] Implement rate limiting
- [ ] Set up HTTPS certificate (Let's Encrypt or commercial)
- [ ] Enable authentication on database
- [ ] Regular security updates and patching

## Deployment Configurations

### Docker
Create a `Dockerfile`:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/out .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "TodoApp.dll"]
```

### Docker Compose
```yaml
version: '3.8'
services:
  todoapp:
    build: .
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
   - Jwt__SecretKey=your-production-secret
      - ConnectionStrings__DefaultConnection=Server=db;Database=tododb;User=sa;Password=YourStrong@Password
  
db:
    image: mcr.microsoft.com/mssql/server:2019-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Password
 ports:
      - "1433:1433"
```

## Troubleshooting Configuration Issues

### Issue: "The JWT secret key not configured" error
**Solution**: 
- Verify JWT:SecretKey is set in appsettings.json
- Check environment variables
- Ensure key is at least 32 characters

### Issue: "Connection string 'DefaultConnection' not found"
**Solution**:
- Verify ConnectionStrings section in appsettings.json
- Check environment-specific appsettings file
- Verify connection string format

### Issue: CORS errors in browser
**Solution**:
- Check AllowedOrigins configuration
- Verify Origin header in request
- Ensure credentials are handled correctly

### Issue: Token validation errors
**Solution**:
- Verify JWT secret key matches between client and server
- Check token expiration time
- Ensure token format is correct (Bearer <token>)

---

For more information, see the main [README.md](README.md) and [API_USAGE.md](API_USAGE.md).
