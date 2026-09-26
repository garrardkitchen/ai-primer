using TodoApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TodoStore>();

var app = builder.Build();

var todos = app.MapGroup("/todos");

todos.MapGet("/", (TodoStore store) => store.All());

todos.MapGet("/{id:int}", (int id, TodoStore store) =>
    store.Find(id) is { } todo ? Results.Ok(todo) : Results.NotFound());

todos.MapPost("/", (NewTodo input, TodoStore store) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
        return Results.ValidationProblem(new Dictionary<string, string[]> { ["title"] = ["Title is required."] });

    var todo = store.Add(input.Title.Trim());
    return Results.Created($"/todos/{todo.Id}", todo);
});

todos.MapPut("/{id:int}/complete", (int id, TodoStore store) =>
    store.Complete(id) is { } todo ? Results.Ok(todo) : Results.NotFound());

todos.MapDelete("/{id:int}", (int id, TodoStore store) =>
    store.Remove(id) ? Results.NoContent() : Results.NotFound());

app.Run();

// Makes Program visible to WebApplicationFactory<Program> in the test project.
public partial class Program;
