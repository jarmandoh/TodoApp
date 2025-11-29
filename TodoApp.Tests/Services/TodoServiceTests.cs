using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TodoApp.Data;
using TodoApp.DTOs;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Tests.Services;

public class TodoServiceTests
{
    private TodoDbContext CreateInMemoryDbContext()
    {
  var options = new DbContextOptionsBuilder<TodoDbContext>()
  .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
      .Options;
   return new TodoDbContext(options);
    }

    private ITodoService CreateTodoService(TodoDbContext context, ILogger<TodoService>? logger = null)
    {
        var loggerMock = logger ?? Mock.Of<ILogger<TodoService>>();
      return new TodoService(context, loggerMock);
    }

    private int CreateTestUser(TodoDbContext context, string email = "test@example.com")
    {
        var user = new User
        {
     Email = email,
            PasswordHash = "hashed_password",
   CreatedAt = DateTime.UtcNow
        };
     context.Users.Add(user);
        context.SaveChanges();
 return user.Id;
  }

    [Fact]
    public async Task CreateTodoAsync_WithValidRequest_ShouldSucceed()
    {
   // Arrange
        var context = CreateInMemoryDbContext();
    var service = CreateTodoService(context);
       var userId = CreateTestUser(context);

 var request = new CreateTodoItemRequest
  {
         Title = "Test Todo",
  Description = "Test Description"
        };

        // Act
     var result = await service.CreateTodoAsync(userId, request);

   // Assert
    Assert.NotNull(result);
   Assert.Equal("Test Todo", result.Title);
        Assert.Equal("Test Description", result.Description);
        Assert.False(result.IsCompleted);
    }

    [Fact]
    public async Task GetAllTodosAsync_ShouldReturnUserTodos()
    {
  // Arrange
      var context = CreateInMemoryDbContext();
        var service = CreateTodoService(context);
      var userId = CreateTestUser(context);

 // Create multiple todos
    await service.CreateTodoAsync(userId, new CreateTodoItemRequest { Title = "Todo 1" });
    await service.CreateTodoAsync(userId, new CreateTodoItemRequest { Title = "Todo 2" });

 // Act
   var result = await service.GetAllTodosAsync(userId);

 // Assert
   Assert.NotNull(result);
   Assert.Equal(2, result.Count);
  }

    [Fact]
public async Task GetAllTodosAsync_WithCompletedFilter_ShouldReturnOnlyCompleted()
  {
  // Arrange
        var context = CreateInMemoryDbContext();
       var service = CreateTodoService(context);
      var userId = CreateTestUser(context);

 var todo1 = await service.CreateTodoAsync(userId, new CreateTodoItemRequest { Title = "Todo 1" });
  var todo2 = await service.CreateTodoAsync(userId, new CreateTodoItemRequest { Title = "Todo 2" });

 // Mark one as completed
        await service.UpdateTodoAsync(todo1.Id, userId, new UpdateTodoItemRequest { IsCompleted = true });

    // Act
   var result = await service.GetAllTodosAsync(userId, "completed");

  // Assert
    Assert.NotNull(result);
     Assert.Single(result);
        Assert.True(result[0].IsCompleted);
    }

    [Fact]
  public async Task UpdateTodoAsync_WithValidRequest_ShouldSucceed()
    {
        // Arrange
 var context = CreateInMemoryDbContext();
    var service = CreateTodoService(context);
        var userId = CreateTestUser(context);

var createdTodo = await service.CreateTodoAsync(userId, new CreateTodoItemRequest { Title = "Original Title" });

   var updateRequest = new UpdateTodoItemRequest
    {
   Title = "Updated Title",
       IsCompleted = true
        };

 // Act
  var result = await service.UpdateTodoAsync(createdTodo.Id, userId, updateRequest);

      // Assert
      Assert.NotNull(result);
     Assert.Equal("Updated Title", result.Title);
      Assert.True(result.IsCompleted);
  }

    [Fact]
    public async Task DeleteTodoAsync_WithValidId_ShouldSucceed()
    {
      // Arrange
   var context = CreateInMemoryDbContext();
     var service = CreateTodoService(context);
      var userId = CreateTestUser(context);

      var createdTodo = await service.CreateTodoAsync(userId, new CreateTodoItemRequest { Title = "Todo to Delete" });

      // Act
    var result = await service.DeleteTodoAsync(createdTodo.Id, userId);

   // Assert
  Assert.True(result);
   var deletedTodo = await service.GetTodoByIdAsync(createdTodo.Id, userId);
    Assert.Null(deletedTodo);
    }

    [Fact]
    public async Task ToggleTodoStatusAsync_ShouldToggleIsCompleted()
    {
      // Arrange
   var context = CreateInMemoryDbContext();
    var service = CreateTodoService(context);
     var userId = CreateTestUser(context);

        var createdTodo = await service.CreateTodoAsync(userId, new CreateTodoItemRequest { Title = "Todo" });
Assert.False(createdTodo.IsCompleted);

     // Act
  await service.ToggleTodoStatusAsync(createdTodo.Id, userId);
        var updatedTodo = await service.GetTodoByIdAsync(createdTodo.Id, userId);

      // Assert
        Assert.NotNull(updatedTodo);
   Assert.True(updatedTodo.IsCompleted);
    }

    [Fact]
  public async Task GetTodoByIdAsync_WithInvalidId_ShouldReturnNull()
    {
       // Arrange
   var context = CreateInMemoryDbContext();
       var service = CreateTodoService(context);
        var userId = CreateTestUser(context);

 // Act
        var result = await service.GetTodoByIdAsync(999, userId);

   // Assert
     Assert.Null(result);
    }
}
