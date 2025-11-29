using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Controllers;
using TodoApp.DTOs;
using TodoApp.Services;

namespace TodoApp.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthenticationService> _mockAuthService;
    private readonly Mock<IValidator<LoginRequest>> _mockLoginValidator;
    private readonly Mock<IValidator<RegisterRequest>> _mockRegisterValidator;
    private readonly Mock<ILogger<AuthController>> _mockLogger;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
      _mockAuthService = new Mock<IAuthenticationService>();
        _mockLoginValidator = new Mock<IValidator<LoginRequest>>();
   _mockRegisterValidator = new Mock<IValidator<RegisterRequest>>();
        _mockLogger = new Mock<ILogger<AuthController>>();

    _controller = new AuthController(
    _mockAuthService.Object,
     _mockLoginValidator.Object,
     _mockRegisterValidator.Object,
    _mockLogger.Object);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturnOkResult()
    {
    // Arrange
        var request = new LoginRequest
       {
   Email = "test@example.com",
      Password = "Password123!"
    };

 _mockLoginValidator
    .Setup(v => v.ValidateAsync(request, default))
          .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        _mockAuthService
       .Setup(s => s.LoginAsync(request.Email, request.Password))
       .ReturnsAsync((true, "Login successful", 1, "test-token"));

  // Act
  var result = await _controller.Login(request);

      // Assert
   var okResult = Assert.IsType<OkObjectResult>(result.Result);
   var response = Assert.IsType<LoginResponse>(okResult.Value);
    Assert.Equal("test@example.com", response.Email);
    Assert.Equal("test-token", response.Token);
   Assert.Equal(1, response.UserId);
    }

    [Fact]
    public async Task Login_WithInvalidEmail_ShouldReturnBadRequest()
    {
   // Arrange
        var request = new LoginRequest
  {
    Email = "invalid-email",
  Password = "Password123!"
 };

 var validationResult = new FluentValidation.Results.ValidationResult(
     new[] { new FluentValidation.Results.ValidationFailure("Email", "Email must be valid") }
  );

        _mockLoginValidator
          .Setup(v => v.ValidateAsync(request, default))
  .ReturnsAsync(validationResult);

 // Act
       var result = await _controller.Login(request);

    // Assert
       var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
     Assert.NotNull(badRequestResult.Value);
   }

    [Fact]
  public async Task Login_WithInvalidCredentials_ShouldReturnUnauthorized()
    {
     // Arrange
    var request = new LoginRequest
       {
     Email = "test@example.com",
  Password = "WrongPassword"
        };

    _mockLoginValidator
    .Setup(v => v.ValidateAsync(request, default))
    .ReturnsAsync(new FluentValidation.Results.ValidationResult());

    _mockAuthService
      .Setup(s => s.LoginAsync(request.Email, request.Password))
     .ReturnsAsync((false, "Invalid email or password", null, null));

  // Act
   var result = await _controller.Login(request);

     // Assert
  var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result.Result);
  Assert.NotNull(unauthorizedResult.Value);
    }

    [Fact]
 public async Task Register_WithValidData_ShouldReturnOk()
    {
  // Arrange
       var request = new RegisterRequest
  {
    Email = "newuser@example.com",
     Password = "SecurePassword123!",
  ConfirmPassword = "SecurePassword123!"
    };

  _mockRegisterValidator
    .Setup(v => v.ValidateAsync(request, default))
 .ReturnsAsync(new FluentValidation.Results.ValidationResult());

 _mockAuthService
        .Setup(s => s.RegisterAsync(request.Email, request.Password))
       .ReturnsAsync((true, "Registration successful"));

 // Act
     var result = await _controller.Register(request);

       // Assert
 var okResult = Assert.IsType<OkObjectResult>(result);
   Assert.NotNull(okResult.Value);
   }

    [Fact]
    public async Task Register_WithDuplicateEmail_ShouldReturnConflict()
    {
 // Arrange
    var request = new RegisterRequest
     {
    Email = "existing@example.com",
  Password = "SecurePassword123!",
        ConfirmPassword = "SecurePassword123!"
   };

 _mockRegisterValidator
    .Setup(v => v.ValidateAsync(request, default))
      .ReturnsAsync(new FluentValidation.Results.ValidationResult());

       _mockAuthService
  .Setup(s => s.RegisterAsync(request.Email, request.Password))
  .ReturnsAsync((false, "Email already registered"));

     // Act
  var result = await _controller.Register(request);

    // Assert
    var conflictResult = Assert.IsType<ConflictObjectResult>(result);
   Assert.NotNull(conflictResult.Value);
   }

    [Fact]
 public async Task Register_WithInvalidPassword_ShouldReturnBadRequest()
    {
  // Arrange
      var request = new RegisterRequest
       {
    Email = "test@example.com",
 Password = "weak",
           ConfirmPassword = "weak"
  };

   var validationResult = new FluentValidation.Results.ValidationResult(
      new[] { new FluentValidation.Results.ValidationFailure("Password", "Password must be at least 8 characters") }
   );

 _mockRegisterValidator
   .Setup(v => v.ValidateAsync(request, default))
     .ReturnsAsync(validationResult);

    // Act
     var result = await _controller.Register(request);

   // Assert
 var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
       Assert.NotNull(badRequestResult.Value);
   }
}
