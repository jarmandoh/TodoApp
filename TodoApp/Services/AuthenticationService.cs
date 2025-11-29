using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Services;

public interface IAuthenticationService
{
    Task<(bool Success, string Message, int? UserId, string? Token)> LoginAsync(string email, string password);
    Task<(bool Success, string Message)> RegisterAsync(string email, string password);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly TodoDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(TodoDbContext context, IJwtService jwtService, ILogger<AuthenticationService> logger)
  {
        _context = context;
        _jwtService = jwtService;
  _logger = logger;
    }

    public async Task<(bool Success, string Message, int? UserId, string? Token)> LoginAsync(string email, string password)
    {
   try
        {
  var user = _context.Users.FirstOrDefault(u => u.Email == email);
    if (user == null)
            {
         _logger.LogWarning($"Login attempt failed: User not found with email {email}");
  return (false, "Invalid email or password", null, null);
          }

  if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
       {
        _logger.LogWarning($"Login attempt failed: Invalid password for email {email}");
 return (false, "Invalid email or password", null, null);
        }

          var token = _jwtService.GenerateToken(user.Id, user.Email);
_logger.LogInformation($"User {email} logged in successfully");
      
  return (true, "Login successful", user.Id, token);
        }
        catch (Exception ex)
        {
   _logger.LogError(ex, "Error during login");
            return (false, "An error occurred during login", null, null);
        }
}

    public async Task<(bool Success, string Message)> RegisterAsync(string email, string password)
    {
        try
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == email);
  if (existingUser != null)
  {
      _logger.LogWarning($"Registration failed: Email {email} already exists");
     return (false, "Email already registered");
}

    var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User
          {
   Email = email,
            PasswordHash = passwordHash,
         CreatedAt = DateTime.UtcNow
     };

            _context.Users.Add(user);
    await _context.SaveChangesAsync();
 
        _logger.LogInformation($"User {email} registered successfully");
            return (true, "Registration successful");
        }
      catch (Exception ex)
        {
    _logger.LogError(ex, "Error during registration");
            return (false, "An error occurred during registration");
        }
}
}
