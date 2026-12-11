namespace Starter.Api.Todos;

public static class TodoEndpoints
{
    public const int MaxTitleLength = 200;

    public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/todos");

        group.MapGet("/", (ITodoStore store) => Results.Ok(store.List()));

        group.MapGet("/{id:guid}", (Guid id, ITodoStore store) =>
            store.Find(id) is { } todo ? Results.Ok(todo) : Results.NotFound());

        group.MapPost("/", (CreateTodo body, ITodoStore store, TimeProvider clock) =>
        {
            if (ValidateTitle(body.Title, required: true) is { } errors)
                return Results.ValidationProblem(errors);

            var todo = store.Add(new Todo(Guid.NewGuid(), body.Title!.Trim(), false, clock.GetUtcNow()));
            return Results.Created($"/todos/{todo.Id}", todo);
        });

        group.MapPatch("/{id:guid}", (Guid id, UpdateTodo body, ITodoStore store) =>
        {
            if (ValidateTitle(body.Title, required: false) is { } errors)
                return Results.ValidationProblem(errors);

            var updated = store.Update(id, t => t with
            {
                Title = body.Title?.Trim() ?? t.Title,
                Done = body.Done ?? t.Done,
            });
            return updated is null ? Results.NotFound() : Results.Ok(updated);
        });

        group.MapDelete("/{id:guid}", (Guid id, ITodoStore store) =>
            store.Remove(id) ? Results.NoContent() : Results.NotFound());

        return app;
    }

    private static Dictionary<string, string[]>? ValidateTitle(string? title, bool required)
    {
        if (title is null)
            return required ? Error("Title is required.") : null;
        if (string.IsNullOrWhiteSpace(title))
            return Error("Title must not be blank.");
        if (title.Trim().Length > MaxTitleLength)
            return Error($"Title must be at most {MaxTitleLength} characters.");
        return null;

        static Dictionary<string, string[]> Error(string message) => new() { ["title"] = [message] };
    }
}
