using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TodoApp.Data;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Tests.Services;

public class AuthenticationServiceTests
{
    private TodoDbContext CreateInMemoryDbContext()
    {
  var options = new DbContextOptionsBuilder<TodoDbContext>()
  .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
      .Options;
    return new TodoDbContext(options);
}

    private IAuthenticationService CreateAuthenticationService(
        TodoDbContext context,
        IJwtService? jwtService = null,
    ILogger<AuthenticationService>? logger = null)
  {
  var jwtServiceMock = jwtService ?? Mock.Of<IJwtService>(
        s => s.GenerateToken(It.IsAny<int>(), It.IsAny<string>()) == "test-token");

        var loggerMock = logger ?? Mock.Of<ILogger<AuthenticationService>>();

   return new AuthenticationService(context, jwtServiceMock, loggerMock);
    }

    [Fact]
    public async Task RegisterAsync_WithValidCredentials_ShouldSucceed()
    {
  // Arrange
        var context = CreateInMemoryDbContext();
  var service = CreateAuthenticationService(context);

        // Act
        var result = await service.RegisterAsync("test@example.com", "SecurePassword123!");

     // Assert
   Assert.True(result.Success);
     Assert.Equal("Registration successful", result.Message);
        Assert.NotNull(context.Users.FirstOrDefault(u => u.Email == "test@example.com"));
   }

    [Fact]
    public async Task RegisterAsync_WithDuplicateEmail_ShouldFail()
 {
        // Arrange
        var context = CreateInMemoryDbContext();
        var service = CreateAuthenticationService(context);

        var email = "test@example.com";
        await service.RegisterAsync(email, "SecurePassword123!");

 // Act
        var result = await service.RegisterAsync(email, "AnotherPassword123!");

  // Assert
        Assert.False(result.Success);
        Assert.Equal("Email already registered", result.Message);
    }

    [Fact]
 public async Task LoginAsync_WithValidCredentials_ShouldSucceed()
    {
    // Arrange
 var context = CreateInMemoryDbContext();
       var service = CreateAuthenticationService(context);

        var email = "test@example.com";
        var password = "SecurePassword123!";

        await service.RegisterAsync(email, password);

   // Act
        var result = await service.LoginAsync(email, password);

        // Assert
        Assert.True(result.Success);
 Assert.Equal("Login successful", result.Message);
        Assert.NotNull(result.Token);
     Assert.NotEqual(0, result.UserId);
  }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ShouldFail()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
       var service = CreateAuthenticationService(context);

        var email = "test@example.com";
     await service.RegisterAsync(email, "SecurePassword123!");

   // Act
        var result = await service.LoginAsync(email, "WrongPassword");

      // Assert
     Assert.False(result.Success);
        Assert.Equal("Invalid email or password", result.Message);
        Assert.Null(result.Token);
    }

    [Fact]
    public async Task LoginAsync_WithNonExistentEmail_ShouldFail()
    {
        // Arrange
     var context = CreateInMemoryDbContext();
   var service = CreateAuthenticationService(context);

    // Act
        var result = await service.LoginAsync("nonexistent@example.com", "SomePassword123!");

   // Assert
    Assert.False(result.Success);
        Assert.Equal("Invalid email or password", result.Message);
     Assert.Null(result.Token);
    }
}
