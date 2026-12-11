using Starter.Api.Todos;

namespace Starter.Api.Tests;

public sealed class InMemoryTodoStoreTests
{
    private static Todo NewTodo(string title) => new(Guid.NewGuid(), title, false, DateTimeOffset.UtcNow);

    [Fact]
    public void Update_missing_id_returns_null()
    {
        var store = new InMemoryTodoStore();
        Assert.Null(store.Update(Guid.NewGuid(), t => t with { Done = true }));
    }

    [Fact]
    public async Task Concurrent_updates_are_not_lost()
    {
        var store = new InMemoryTodoStore();
        var todo = store.Add(NewTodo("counter"));

        // Each update appends one char; a lost update would leave the title short.
        await Task.WhenAll(Enumerable.Range(0, 200).Select(_ =>
            Task.Run(() => store.Update(todo.Id, t => t with { Title = t.Title + "!" }))));

        Assert.Equal("counter".Length + 200, store.Find(todo.Id)!.Title.Length);
    }
}
