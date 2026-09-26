using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TodoApi;

namespace TodoApi.Tests;

public sealed class TodoEndpointsTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_WithTitle_CreatesTodo()
    {
        var response = await _client.PostAsJsonAsync("/todos", new NewTodo("Buy milk"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var todo = await response.Content.ReadFromJsonAsync<Todo>();
        Assert.NotNull(todo);
        Assert.Equal("Buy milk", todo.Title);
        Assert.False(todo.IsComplete);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Post_WithoutTitle_ReturnsBadRequest(string? title)
    {
        var response = await _client.PostAsJsonAsync("/todos", new NewTodo(title));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Complete_ExistingTodo_MarksItComplete()
    {
        var created = await (await _client.PostAsJsonAsync("/todos", new NewTodo("Walk the dog")))
            .Content.ReadFromJsonAsync<Todo>();

        var response = await _client.PutAsync($"/todos/{created!.Id}/complete", content: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var todo = await response.Content.ReadFromJsonAsync<Todo>();
        Assert.True(todo!.IsComplete);
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/todos/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
