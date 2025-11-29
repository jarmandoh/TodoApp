using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace TodoApp.Services;

public interface IJwtService
{
    string GenerateToken(int userId, string email);
}

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<JwtService> _logger;

    public JwtService(IConfiguration configuration, ILogger<JwtService> logger)
    {
      _configuration = configuration;
        _logger = logger;
    }

    public string GenerateToken(int userId, string email)
    {
        try
 {
      var secretKey = _configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT secret key not configured");
      var issuer = _configuration["Jwt:Issuer"] ?? "TodoApp";
            var audience = _configuration["Jwt:Audience"] ?? "TodoAppUsers";
        var expiryMinutes = int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "60");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
         var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

     var claims = new[]
            {
       new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
     new Claim(ClaimTypes.Email, email),
          new Claim("sub", userId.ToString())
      };

     var token = new JwtSecurityToken(
      issuer: issuer,
                audience: audience,
         claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
  signingCredentials: creds
            );

     return new JwtSecurityTokenHandler().WriteToken(token);
  }
  catch (Exception ex)
   {
         _logger.LogError(ex, "Error generating JWT token");
  throw;
        }
    }
}
