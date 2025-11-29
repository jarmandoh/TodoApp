using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Controllers;
using TodoApp.DTOs;
using TodoApp.Services;

namespace TodoApp.Tests.Controllers;

public class TodosControllerTests
{
    private readonly Mock<ITodoService> _mockTodoService;
    private readonly Mock<IValidator<CreateTodoItemRequest>> _mockCreateValidator;
    private readonly Mock<IValidator<UpdateTodoItemRequest>> _mockUpdateValidator;
    private readonly Mock<ILogger<TodosController>> _mockLogger;
    private readonly TodosController _controller;
    private readonly int _testUserId = 1;

    public TodosControllerTests()
    {
      _mockTodoService = new Mock<ITodoService>();
 _mockCreateValidator = new Mock<IValidator<CreateTodoItemRequest>>();
      _mockUpdateValidator = new Mock<IValidator<UpdateTodoItemRequest>>();
   _mockLogger = new Mock<ILogger<TodosController>>();

        _controller = new TodosController(
    _mockTodoService.Object,
   _mockCreateValidator.Object,
    _mockUpdateValidator.Object,
        _mockLogger.Object);

    // Setup user context
        var claims = new List<Claim>
       {
         new Claim(ClaimTypes.NameIdentifier, _testUserId.ToString())
        };
       var claimsIdentity = new ClaimsIdentity(claims, "TestAuth");
   var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
    _controller.ControllerContext = new ControllerContext
  {
         HttpContext = new DefaultHttpContext { User = claimsPrincipal }
  };
    }

    [Fact]
    public async Task GetAllTodos_ShouldReturnOkResult()
    {
       // Arrange
      var todos = new List<TodoItemResponse>
     {
      new TodoItemResponse { Id = 1, Title = "Todo 1", IsCompleted = false },
  new TodoItemResponse { Id = 2, Title = "Todo 2", IsCompleted = true }
    };

  _mockTodoService
      .Setup(s => s.GetAllTodosAsync(_testUserId, null))
      .ReturnsAsync(todos);

    // Act
     var result = await _controller.GetAllTodos(null);

// Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
   var returnedTodos = Assert.IsType<List<TodoItemResponse>>(okResult.Value);
   Assert.Equal(2, returnedTodos.Count);
    }

    [Fact]
    public async Task GetTodoById_WithValidId_ShouldReturnOkResult()
    {
      // Arrange
  var todoId = 1;
     var todo = new TodoItemResponse
        {
  Id = todoId,
     Title = "Test Todo",
 IsCompleted = false
        };

  _mockTodoService
 .Setup(s => s.GetTodoByIdAsync(todoId, _testUserId))
    .ReturnsAsync(todo);

    // Act
       var result = await _controller.GetTodoById(todoId);

  // Assert
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
    var returnedTodo = Assert.IsType<TodoItemResponse>(okResult.Value);
     Assert.Equal("Test Todo", returnedTodo.Title);
   }

    [Fact]
    public async Task GetTodoById_WithInvalidId_ShouldReturnNotFound()
    {
      // Arrange
   var todoId = 999;

 _mockTodoService
  .Setup(s => s.GetTodoByIdAsync(todoId, _testUserId))
       .ReturnsAsync((TodoItemResponse?)null);

   // Act
   var result = await _controller.GetTodoById(todoId);

  // Assert
       var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
   Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
   public async Task CreateTodo_WithValidRequest_ShouldReturnCreatedAtAction()
    {
      // Arrange
      var request = new CreateTodoItemRequest
 {
    Title = "New Todo",
       Description = "Test Description"
     };

  var createdTodo = new TodoItemResponse
        {
     Id = 1,
    Title = request.Title,
 Description = request.Description,
          IsCompleted = false
   };

 _mockCreateValidator
      .Setup(v => v.ValidateAsync(request, default))
         .ReturnsAsync(new FluentValidation.Results.ValidationResult());

   _mockTodoService
      .Setup(s => s.CreateTodoAsync(_testUserId, request))
    .ReturnsAsync(createdTodo);

    // Act
        var result = await _controller.CreateTodo(request);

  // Assert
   var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
 Assert.Equal(nameof(TodosController.GetTodoById), createdResult.ActionName);
  var returnedTodo = Assert.IsType<TodoItemResponse>(createdResult.Value);
   Assert.Equal("New Todo", returnedTodo.Title);
  }

    [Fact]
    public async Task UpdateTodo_WithValidRequest_ShouldReturnOkResult()
    {
    // Arrange
       var todoId = 1;
 var request = new UpdateTodoItemRequest
     {
      Title = "Updated Todo",
      IsCompleted = true
    };

      var updatedTodo = new TodoItemResponse
    {
Id = todoId,
       Title = request.Title,
      IsCompleted = true
       };

 _mockUpdateValidator
    .Setup(v => v.ValidateAsync(request, default))
     .ReturnsAsync(new FluentValidation.Results.ValidationResult());

   _mockTodoService
    .Setup(s => s.UpdateTodoAsync(todoId, _testUserId, request))
       .ReturnsAsync(updatedTodo);

    // Act
  var result = await _controller.UpdateTodo(todoId, request);

 // Assert
     var okResult = Assert.IsType<OkObjectResult>(result.Result);
 var returnedTodo = Assert.IsType<TodoItemResponse>(okResult.Value);
     Assert.Equal("Updated Todo", returnedTodo.Title);
  }

    [Fact]
   public async Task DeleteTodo_WithValidId_ShouldReturnNoContent()
    {
      // Arrange
  var todoId = 1;

 _mockTodoService
   .Setup(s => s.DeleteTodoAsync(todoId, _testUserId))
        .ReturnsAsync(true);

 // Act
 var result = await _controller.DeleteTodo(todoId);

  // Assert
    Assert.IsType<NoContentResult>(result);
   }

    [Fact]
    public async Task DeleteTodo_WithInvalidId_ShouldReturnNotFound()
    {
      // Arrange
 var todoId = 999;

     _mockTodoService
   .Setup(s => s.DeleteTodoAsync(todoId, _testUserId))
       .ReturnsAsync(false);

 // Act
     var result = await _controller.DeleteTodo(todoId);

      // Assert
     var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
   Assert.NotNull(notFoundResult.Value);
    }

    [Fact]
  public async Task ToggleTodoStatus_WithValidId_ShouldReturnNoContent()
    {
   // Arrange
  var todoId = 1;

 _mockTodoService
  .Setup(s => s.ToggleTodoStatusAsync(todoId, _testUserId))
        .ReturnsAsync(true);

    // Act
       var result = await _controller.ToggleTodoStatus(todoId);

       // Assert
Assert.IsType<NoContentResult>(result);
    }
}
