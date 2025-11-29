using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TodoApp.Data;
using TodoApp.DTOs;
using TodoApp.Middleware;
using TodoApp.Services;
using TodoApp.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add configuration from appsettings
var configuration = builder.Configuration;

// Add DbContext
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseInMemoryDatabase("TodoDb"));

// Add Authentication
var jwtSecretKey = configuration["Jwt:SecretKey"] ?? "your-super-secret-key-that-is-long-enough-for-hs256-algorithm";
builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
       ValidateIssuer = true,
     ValidIssuer = configuration["Jwt:Issuer"] ?? "TodoApp",
      ValidateAudience = true,
        ValidAudience = configuration["Jwt:Audience"] ?? "TodoAppUsers",
            ValidateLifetime = true,
    ClockSkew = TimeSpan.Zero
      };
 });

// Add services
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<IJwtService, JwtService>();

// Add validators
builder.Services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
builder.Services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
builder.Services.AddScoped<IValidator<CreateTodoItemRequest>, CreateTodoItemRequestValidator>();
builder.Services.AddScoped<IValidator<UpdateTodoItemRequest>, UpdateTodoItemRequestValidator>();

// Add controllers
builder.Services.AddControllers();

// Add OpenApi
builder.Services.AddOpenApi();

// Add CORS if needed
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
 {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
 .AllowAnyHeader();
    });
});

var app = builder.Build();

// Use middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
