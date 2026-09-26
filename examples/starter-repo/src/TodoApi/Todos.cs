namespace TodoApi;

/// <summary>A single to-do item.</summary>
public sealed record Todo(int Id, string Title, bool IsComplete);

/// <summary>Request body for creating a to-do.</summary>
public sealed record NewTodo(string? Title);

/// <summary>
/// Thread-safe, in-memory store. Deliberately simple so the course can focus on the AI tooling,
/// not on databases.
/// </summary>
public sealed class TodoStore
{
    private readonly Lock _gate = new();
    private readonly Dictionary<int, Todo> _items = [];
    private int _nextId = 1;

    public IReadOnlyList<Todo> All()
    {
        lock (_gate) return [.. _items.Values.OrderBy(t => t.Id)];
    }

    public Todo? Find(int id)
    {
        lock (_gate) return _items.GetValueOrDefault(id);
    }

    public Todo Add(string title)
    {
        lock (_gate)
        {
            var todo = new Todo(_nextId++, title, IsComplete: false);
            _items[todo.Id] = todo;
            return todo;
        }
    }

    public Todo? Complete(int id)
    {
        lock (_gate)
        {
            if (!_items.TryGetValue(id, out var todo)) return null;
            return _items[id] = todo with { IsComplete = true };
        }
    }

    public bool Remove(int id)
    {
        lock (_gate) return _items.Remove(id);
    }
}
