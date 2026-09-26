#!/usr/bin/env -S dotnet --
// review-loop.cs: an agent *graph* with a loop (the evaluator-optimizer pattern), built with the
// Microsoft Agent Framework workflow engine. .NET 10 file-based app.
//
//            ┌──────────── feedback (not approved) ────────────┐
//            ▼                                                  │
//   start ─► Writer ──── draft ────► Reviewer ──── approved ────┴──► Publisher ─► output
//
// The "agents" here are plain C# so the sample runs offline with no API key. In a real app, each
// executor would call an LLM (see the Agent Framework docs). The graph wiring stays the same.
//
//   dotnet run --file review-loop.cs

#:package Microsoft.Agents.AI.Workflows@1.22.0
#:package Microsoft.Agents.AI.Workflows.Generators@1.22.0
#:property PublishAot=false

using Microsoft.Agents.AI.Workflows;

var writer = new WriterExecutor();
var reviewer = new ReviewerExecutor(maxRounds: 5);
var publisher = new PublisherExecutor();

// Nodes are executors; edges carry typed messages. Conditional edges create the loop.
var workflow = new WorkflowBuilder(writer)
    .AddEdge(writer, reviewer)
    .AddEdge<Review>(reviewer, writer, condition: r => r is { Approved: false })
    .AddEdge<Review>(reviewer, publisher, condition: r => r is { Approved: true })
    .WithOutputFrom(publisher)
    .Build();

Run run = await InProcessExecution.RunAsync(workflow, "Write a tagline for TodoApi");

foreach (WorkflowEvent evt in run.NewEvents)
{
    switch (evt)
    {
        case WorkflowOutputEvent output:
            Console.WriteLine($"\n🌟 Published: {output.Data}");
            break;
        case ExecutorFailedEvent or WorkflowErrorEvent:
            Console.Error.WriteLine($"❌ {evt}"); // failures arrive as events, not exceptions
            return 1;
    }
}
return 0;

// ---- Messages ------------------------------------------------------------------------------
public sealed record Draft(int Round, string Text);
public sealed record Review(bool Approved, string Feedback, Draft Draft);

// ---- Nodes ---------------------------------------------------------------------------------

/// The optimizer: writes a draft, then improves it using the reviewer's feedback.
internal sealed partial class WriterExecutor() : Executor("Writer")
{
    // Canned attempts stand in for LLM output, each one fixing the previous feedback.
    private static readonly string[] Attempts =
    [
        "TodoApi is an application programming interface for managing your list of things to do",
        "TodoApi: manage tasks",
        "TodoApi: get things done, one tested endpoint at a time",
    ];

    [MessageHandler]
    private ValueTask<Draft> StartAsync(string brief, IWorkflowContext context) => Write(round: 1);

    [MessageHandler]
    private ValueTask<Draft> ReviseAsync(Review review, IWorkflowContext context) => Write(review.Draft.Round + 1);

    private static ValueTask<Draft> Write(int round)
    {
        var draft = new Draft(round, Attempts[Math.Min(round, Attempts.Length) - 1]);
        Console.WriteLine($"✍️  Writer   (round {round}): {draft.Text}");
        return ValueTask.FromResult(draft); // the return value travels along the outgoing edge
    }
}

/// The evaluator: checks the draft against clear, testable criteria.
internal sealed partial class ReviewerExecutor(int maxRounds) : Executor("Reviewer")
{
    [MessageHandler]
    private ValueTask<Review> HandleAsync(Draft draft, IWorkflowContext context)
    {
        string? problem =
            draft.Text.Length > 60 ? $"too long ({draft.Text.Length} chars, max 60)" :
            !draft.Text.Contains("tested") ? "mention that the API is tested" :
            null;

        // A loop must always have an exit: stop after maxRounds even if the criteria aren't met.
        var approved = problem is null || draft.Round >= maxRounds;
        Console.WriteLine(approved ? "✅ Reviewer: APPROVED" : $"🔁 Reviewer: NEEDS_CHANGES, {problem}");
        return ValueTask.FromResult(new Review(approved, problem ?? "", draft));
    }
}

[YieldsOutput(typeof(string))] // required when an executor yields workflow output itself
internal sealed partial class PublisherExecutor() : Executor("Publisher")
{
    [MessageHandler]
    private async ValueTask HandleAsync(Review review, IWorkflowContext context) =>
        await context.YieldOutputAsync($"{review.Draft.Text} (after {review.Draft.Round} round(s))");
}
