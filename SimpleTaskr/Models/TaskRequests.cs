namespace SimpleTaskr.Models;

public sealed record CreateTaskRequest
{
    public string? Title { get; init; }
    public string? Description { get; init; }
    public bool IsCompleted { get; init; }
    public int? UserId { get; init; }
}

public sealed record UpdateTaskRequest
{
    public int? Id { get; init; }
    public string? Title { get; init; }
    public string? Description { get; init; }
    public bool? IsCompleted { get; init; }
}
