namespace Starter.Api.Todos;

public sealed record Todo(Guid Id, string Title, bool Done, DateTimeOffset CreatedAt);

public sealed record CreateTodo(string? Title);

public sealed record UpdateTodo(string? Title, bool? Done);
