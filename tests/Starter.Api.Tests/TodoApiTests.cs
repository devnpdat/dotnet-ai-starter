using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Starter.Api.Todos;

namespace Starter.Api.Tests;

public sealed class TodoApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    // A fresh factory per test keeps the in-memory store isolated.
    private readonly HttpClient _client = factory.WithWebHostBuilder(_ => { }).CreateClient();

    [Fact]
    public async Task Health_returns_ok()
    {
        var res = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact]
    public async Task Create_then_get_returns_the_todo()
    {
        var created = await _client.PostAsJsonAsync("/todos", new { title = "  write tests first  " });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var todo = await created.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(todo);
        Assert.Equal("write tests first", todo.Title);
        Assert.False(todo.Done);
        Assert.Equal($"/todos/{todo.Id}", created.Headers.Location?.ToString());

        var fetched = await _client.GetFromJsonAsync<Todo>($"/todos/{todo.Id}");
        Assert.Equal(todo, fetched);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_rejects_missing_or_blank_title(string? title)
    {
        var res = await _client.PostAsJsonAsync("/todos", new { title });
        await AssertValidationError(res, "title");
    }

    [Fact]
    public async Task Create_rejects_title_over_max_length()
    {
        var res = await _client.PostAsJsonAsync("/todos",
            new { title = new string('x', TodoEndpoints.MaxTitleLength + 1) });
        await AssertValidationError(res, "title");
    }

    [Fact]
    public async Task Patch_updates_only_the_given_fields()
    {
        var todo = await Create("ship it");

        var res = await _client.PatchAsJsonAsync($"/todos/{todo.Id}", new { done = true });
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

        var updated = await res.Content.ReadFromJsonAsync<Todo>();
        Assert.Equal(todo with { Done = true }, updated);
    }

    [Fact]
    public async Task Patch_rejects_blank_title()
    {
        var todo = await Create("keep me");
        var res = await _client.PatchAsJsonAsync($"/todos/{todo.Id}", new { title = " " });
        await AssertValidationError(res, "title");
    }

    [Fact]
    public async Task Delete_removes_the_todo()
    {
        var todo = await Create("temporary");

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/todos/{todo.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/todos/{todo.Id}")).StatusCode);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PATCH")]
    [InlineData("DELETE")]
    public async Task Unknown_id_returns_404(string method)
    {
        var req = new HttpRequestMessage(new HttpMethod(method), $"/todos/{Guid.NewGuid()}");
        if (method == "PATCH") req.Content = JsonContent.Create(new { done = true });

        var res = await _client.SendAsync(req);
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task List_returns_todos_in_creation_order()
    {
        var a = await Create("first");
        var b = await Create("second");

        var list = await _client.GetFromJsonAsync<List<Todo>>("/todos");
        Assert.Equal([a.Id, b.Id], list!.Select(t => t.Id));
    }

    private async Task<Todo> Create(string title)
    {
        var res = await _client.PostAsJsonAsync("/todos", new { title });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<Todo>())!;
    }

    private static async Task AssertValidationError(HttpResponseMessage res, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.True(problem!.Errors.ContainsKey(field), $"expected a validation error for '{field}'");
    }
}
