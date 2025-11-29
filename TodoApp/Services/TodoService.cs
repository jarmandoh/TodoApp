using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.DTOs;
using TodoApp.Models;

namespace TodoApp.Services;

public interface ITodoService
{
    Task<List<TodoItemResponse>> GetAllTodosAsync(int userId, string? status = null);
    Task<TodoItemResponse?> GetTodoByIdAsync(int id, int userId);
    Task<TodoItemResponse> CreateTodoAsync(int userId, CreateTodoItemRequest request);
    Task<TodoItemResponse?> UpdateTodoAsync(int id, int userId, UpdateTodoItemRequest request);
    Task<bool> DeleteTodoAsync(int id, int userId);
    Task<bool> ToggleTodoStatusAsync(int id, int userId);
}

public class TodoService : ITodoService
{
    private readonly TodoDbContext _context;
    private readonly ILogger<TodoService> _logger;

    public TodoService(TodoDbContext context, ILogger<TodoService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<TodoItemResponse>> GetAllTodosAsync(int userId, string? status = null)
    {
        try
      {
            var query = _context.TodoItems.Where(t => t.UserId == userId);

            if (!string.IsNullOrEmpty(status))
        {
                if (status.ToLower() == "completed")
                {
 query = query.Where(t => t.IsCompleted);
     }
                else if (status.ToLower() == "pending")
                {
       query = query.Where(t => !t.IsCompleted);
    }
            }

   var todos = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();

      return todos.Select(MapToResponse).ToList();
        }
catch (Exception ex)
 {
         _logger.LogError(ex, "Error fetching todos");
      throw;
        }
    }

    public async Task<TodoItemResponse?> GetTodoByIdAsync(int id, int userId)
    {
        try
        {
            var todo = await _context.TodoItems
       .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            return todo == null ? null : MapToResponse(todo);
        }
        catch (Exception ex)
        {
  _logger.LogError(ex, "Error fetching todo");
throw;
     }
    }

    public async Task<TodoItemResponse> CreateTodoAsync(int userId, CreateTodoItemRequest request)
    {
        try
    {
            var todo = new TodoItem
      {
     UserId = userId,
                Title = request.Title,
      Description = request.Description,
        IsCompleted = false,
    CreatedAt = DateTime.UtcNow
            };

            _context.TodoItems.Add(todo);
        await _context.SaveChangesAsync();

      _logger.LogInformation($"Todo created for user {userId}: {todo.Id}");
            return MapToResponse(todo);
        }
        catch (Exception ex)
        {
  _logger.LogError(ex, "Error creating todo");
         throw;
 }
    }

    public async Task<TodoItemResponse?> UpdateTodoAsync(int id, int userId, UpdateTodoItemRequest request)
    {
        try
        {
       var todo = await _context.TodoItems
      .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

         if (todo == null)
      {
   return null;
         }

   if (!string.IsNullOrEmpty(request.Title))
   {
       todo.Title = request.Title;
         }

   if (request.Description != null)
            {
todo.Description = request.Description;
        }

     if (request.IsCompleted.HasValue)
         {
       todo.IsCompleted = request.IsCompleted.Value;
      }

    todo.UpdatedAt = DateTime.UtcNow;

      _context.TodoItems.Update(todo);
            await _context.SaveChangesAsync();

   _logger.LogInformation($"Todo updated for user {userId}: {id}");
            return MapToResponse(todo);
  }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating todo");
            throw;
        }
    }

    public async Task<bool> DeleteTodoAsync(int id, int userId)
    {
        try
        {
     var todo = await _context.TodoItems
    .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (todo == null)
            {
       return false;
      }

            _context.TodoItems.Remove(todo);
      await _context.SaveChangesAsync();

            _logger.LogInformation($"Todo deleted for user {userId}: {id}");
return true;
        }
  catch (Exception ex)
        {
     _logger.LogError(ex, "Error deleting todo");
        throw;
     }
    }

    public async Task<bool> ToggleTodoStatusAsync(int id, int userId)
    {
        try
   {
    var todo = await _context.TodoItems
       .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (todo == null)
   {
      return false;
            }

            todo.IsCompleted = !todo.IsCompleted;
       todo.UpdatedAt = DateTime.UtcNow;

          _context.TodoItems.Update(todo);
     await _context.SaveChangesAsync();

            _logger.LogInformation($"Todo status toggled for user {userId}: {id}");
            return true;
     }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling todo status");
        throw;
 }
    }

    private static TodoItemResponse MapToResponse(TodoItem todo)
    {
        return new TodoItemResponse
        {
       Id = todo.Id,
     Title = todo.Title,
            Description = todo.Description,
     IsCompleted = todo.IsCompleted,
CreatedAt = todo.CreatedAt,
     UpdatedAt = todo.UpdatedAt
     };
    }
}
