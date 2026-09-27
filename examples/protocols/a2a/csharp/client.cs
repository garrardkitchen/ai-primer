// A2A client: discover an agent from its Agent Card, then send it one message.
// Run:  dotnet run --file client.cs                                   (talks to http://localhost:5100)
//       dotnet run --file client.cs -- http://localhost:5101 "requests 2.31.0 -> 2.32.3"
#:package A2A@1.0.0-preview2

using System.Text;
using A2A;

Console.OutputEncoding = Encoding.UTF8; // emoji on Windows consoles too

var baseUrl = args.Length > 0 ? args[0] : "http://localhost:5100";
var text = args.Length > 1 ? args[1] : "Newtonsoft.Json 12.0.3 -> 13.0.4";

try
{
    // 1. Discovery: GET {baseUrl}/.well-known/agent-card.json
    var card = await new A2ACardResolver(new Uri(baseUrl)).GetAgentCardAsync();
    Console.WriteLine($"Agent card from {baseUrl.TrimEnd('/')}/.well-known/agent-card.json");
    Console.WriteLine($"  Name:        {card.Name}");
    Console.WriteLine($"  Description: {card.Description}");
    Console.WriteLine($"  Version:     {card.Version}");
    foreach (var i in card.SupportedInterfaces)
        Console.WriteLine($"  Endpoint:    {i.ProtocolBinding} {i.Url} (protocol {i.ProtocolVersion})");
    Console.WriteLine("  Skills:");
    foreach (var skill in card.Skills)
    {
        Console.WriteLine($"    - {skill.Id} ({skill.Name}): {skill.Description}");
        foreach (var example in skill.Examples ?? []) Console.WriteLine($"      e.g. {example}");
    }

    // 2. Pick the JSON-RPC endpoint the card advertises and send a message (JSON-RPC method "SendMessage").
    var endpoint = card.SupportedInterfaces.FirstOrDefault(i => i.ProtocolBinding == ProtocolBindingNames.JsonRpc)
        ?? throw new InvalidOperationException("The agent does not advertise a JSONRPC interface.");
    var client = new A2AClient(new Uri(endpoint.Url));

    var response = await client.SendMessageAsync(new SendMessageRequest
    {
        Message = new Message
        {
            Role = Role.User,
            MessageId = Guid.NewGuid().ToString("N"),
            Parts = [Part.FromText(text)],
        },
    });

    // 3. The agent may answer with a Message (quick reply) or a Task (tracked work with artifacts).
    var reply = response.PayloadCase switch
    {
        SendMessageResponseCase.Message => TextOf(response.Message!.Parts),
        SendMessageResponseCase.Task => TaskText(response.Task!),
        _ => "(empty response)",
    };
    Console.WriteLine();
    Console.WriteLine($"You:   {text}");
    Console.WriteLine($"Agent: {reply}");
    return 0;
}
catch (Exception ex) when (ex is HttpRequestException or A2AException or InvalidOperationException or TaskCanceledException)
{
    Console.Error.WriteLine($"Could not talk to the agent at {baseUrl}: {ex.Message}"
        + (ex.InnerException is { } inner ? $" ({inner.Message})" : ""));
    return 1;
}

static string TextOf(IEnumerable<Part> parts) =>
    string.Join("\n", parts.Where(p => p.Text is not null).Select(p => p.Text));

static string TaskText(AgentTask task)
{
    var artifacts = string.Join("\n", (task.Artifacts ?? []).Select(a => TextOf(a.Parts)).Where(t => t.Length > 0));
    return artifacts.Length > 0 ? artifacts : $"(task {task.Id} is {task.Status.State})";
}
