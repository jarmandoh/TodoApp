using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TodoApp.DTOs;
using TodoApp.Services;

namespace TodoApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IValidator<RegisterRequest> _registerValidator;
private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthenticationService authService,
     IValidator<LoginRequest> loginValidator,
        IValidator<RegisterRequest> registerValidator,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _loginValidator = loginValidator;
        _registerValidator = registerValidator;
        _logger = logger;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
  public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
   try
        {
     var validationResult = await _loginValidator.ValidateAsync(request);
          if (!validationResult.IsValid)
  {
     return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
          }

       var (success, message, userId, token) = await _authService.LoginAsync(request.Email, request.Password);

   if (!success)
 {
           _logger.LogWarning($"Login failed for email: {request.Email}");
          return Unauthorized(new { message });
      }

   var response = new LoginResponse
            {
      UserId = userId!.Value,
      Email = request.Email,
                Token = token!
         };

          _logger.LogInformation($"User {request.Email} logged in successfully");
         return Ok(response);
        }
        catch (Exception ex)
     {
     _logger.LogError(ex, "Error in Login endpoint");
     return StatusCode(500, new { message = "An error occurred during login" });
        }
    }

    [HttpPost("register")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<ActionResult> Register([FromBody] RegisterRequest request)
    {
     try
        {
            var validationResult = await _registerValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
       {
          return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
            }

    var (success, message) = await _authService.RegisterAsync(request.Email, request.Password);

   if (!success)
    {
            if (message.Contains("already registered"))
    {
        return Conflict(new { message });
       }
           return BadRequest(new { message });
            }

          _logger.LogInformation($"User {request.Email} registered successfully");
       return Ok(new { message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Register endpoint");
   return StatusCode(500, new { message = "An error occurred during registration" });
     }
    }
}
