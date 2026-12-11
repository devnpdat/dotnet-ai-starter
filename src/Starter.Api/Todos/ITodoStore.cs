using System.Collections.Concurrent;

namespace Starter.Api.Todos;

public interface ITodoStore
{
    IReadOnlyList<Todo> List();
    Todo? Find(Guid id);
    Todo Add(Todo todo);
    Todo? Update(Guid id, Func<Todo, Todo> change);
    bool Remove(Guid id);
}

/// <summary>Thread-safe in-memory store. Swap for a real database behind the same interface.</summary>
public sealed class InMemoryTodoStore : ITodoStore
{
    private readonly ConcurrentDictionary<Guid, Todo> _items = new();

    public IReadOnlyList<Todo> List() => _items.Values.OrderBy(t => t.CreatedAt).ToList();

    public Todo? Find(Guid id) => _items.GetValueOrDefault(id);

    public Todo Add(Todo todo) => _items[todo.Id] = todo;

    public Todo? Update(Guid id, Func<Todo, Todo> change)
    {
        while (_items.TryGetValue(id, out var current))
        {
            var next = change(current);
            if (_items.TryUpdate(id, next, current)) return next;
        }
        return null;
    }

    public bool Remove(Guid id) => _items.TryRemove(id, out _);
}
