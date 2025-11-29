using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TodoApp.DTOs;
using TodoApp.Services;

namespace TodoApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;
    private readonly IValidator<CreateTodoItemRequest> _createValidator;
    private readonly IValidator<UpdateTodoItemRequest> _updateValidator;
    private readonly ILogger<TodosController> _logger;

    public TodosController(
        ITodoService todoService,
        IValidator<CreateTodoItemRequest> createValidator,
        IValidator<UpdateTodoItemRequest> updateValidator,
        ILogger<TodosController> logger)
    {
        _todoService = todoService;
    _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    private int GetUserId()
    {
      var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
     if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
      throw new UnauthorizedAccessException("User ID not found in claims");
        }
    return userId;
    }

    [HttpGet]
  [ProducesResponseType(typeof(List<TodoItemResponse>), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<List<TodoItemResponse>>> GetAllTodos([FromQuery] string? status = null)
    {
        try
        {
  var userId = GetUserId();
            var todos = await _todoService.GetAllTodosAsync(userId, status);
         return Ok(todos);
      }
        catch (Exception ex)
  {
 _logger.LogError(ex, "Error fetching todos");
            return StatusCode(500, new { message = "An error occurred while fetching todos" });
        }
  }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TodoItemResponse), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<TodoItemResponse>> GetTodoById(int id)
    {
      try
   {
         var userId = GetUserId();
    var todo = await _todoService.GetTodoByIdAsync(id, userId);
      
     if (todo == null)
            {
        return NotFound(new { message = "Todo not found" });
            }
            
  return Ok(todo);
        }
        catch (Exception ex)
        {
    _logger.LogError(ex, "Error fetching todo");
            return StatusCode(500, new { message = "An error occurred while fetching the todo" });
    }
    }

    [HttpPost]
    [ProducesResponseType(typeof(TodoItemResponse), 201)]
 [ProducesResponseType(400)]
  [ProducesResponseType(401)]
    public async Task<ActionResult<TodoItemResponse>> CreateTodo([FromBody] CreateTodoItemRequest request)
    {
   try
  {
            var validationResult = await _createValidator.ValidateAsync(request);
  if (!validationResult.IsValid)
       {
                return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
    }

     var userId = GetUserId();
            var todo = await _todoService.CreateTodoAsync(userId, request);
       
            _logger.LogInformation($"Todo created: {todo.Id}");
            return CreatedAtAction(nameof(GetTodoById), new { id = todo.Id }, todo);
     }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating todo");
  return StatusCode(500, new { message = "An error occurred while creating the todo" });
  }
    }

    [HttpPut("{id}")]
 [ProducesResponseType(typeof(TodoItemResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<TodoItemResponse>> UpdateTodo(int id, [FromBody] UpdateTodoItemRequest request)
    {
        try
{
      var validationResult = await _updateValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
         {
          return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
       }

       var userId = GetUserId();
     var todo = await _todoService.UpdateTodoAsync(id, userId, request);
  
            if (todo == null)
       {
     return NotFound(new { message = "Todo not found" });
 }

 _logger.LogInformation($"Todo updated: {id}");
return Ok(todo);
    }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating todo");
      return StatusCode(500, new { message = "An error occurred while updating the todo" });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult> DeleteTodo(int id)
    {
        try
        {
   var userId = GetUserId();
         var success = await _todoService.DeleteTodoAsync(id, userId);
         
            if (!success)
            {
       return NotFound(new { message = "Todo not found" });
     }

          _logger.LogInformation($"Todo deleted: {id}");
    return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting todo");
     return StatusCode(500, new { message = "An error occurred while deleting the todo" });
        }
    }

    [HttpPatch("{id}/toggle")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<ActionResult> ToggleTodoStatus(int id)
    {
        try
    {
            var userId = GetUserId();
      var success = await _todoService.ToggleTodoStatusAsync(id, userId);
  
        if (!success)
       {
         return NotFound(new { message = "Todo not found" });
        }

    _logger.LogInformation($"Todo status toggled: {id}");
  return NoContent();
        }
   catch (Exception ex)
   {
  _logger.LogError(ex, "Error toggling todo status");
        return StatusCode(500, new { message = "An error occurred while toggling the todo status" });
        }
    }
}
