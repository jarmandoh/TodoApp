namespace TodoApp.DTOs;

public class CreateTodoItemRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateTodoItemRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public bool? IsCompleted { get; set; }
}

public class TodoItemResponse
{
    public int Id { get; set; }
  public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
  public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
