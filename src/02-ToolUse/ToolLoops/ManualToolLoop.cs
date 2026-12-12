using System.Diagnostics;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.ToolLoops;

/// <summary>
/// The tool loop written by hand: send the prompt, run the tools the model asks for, send the results back,
/// and repeat until the model answers without asking for a tool.
/// </summary>
public sealed class ManualToolLoop(IChatClient client, IReadOnlyList<AIFunction> tools, int maxToolRounds)
{
    public const string Name = "Manual loop";

    private readonly Dictionary<string, AIFunction> _toolsByName = tools.ToDictionary(t => t.Name);
    private readonly ChatOptions _options = new() { Tools = [.. tools] };

    public async Task<ToolLoopResult> RunAsync(string prompt, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        List<ChatMessage> messages = [new(ChatRole.User, prompt)];
        var usage = new UsageDetails();

        var response = await ChatAsync(messages, usage, cancellationToken);

        // A small model can keep asking for tools, so cap the rounds, as MaximumIterationsPerRequest does
        // for UseFunctionInvocation().
        for (var round = 0; round < maxToolRounds && GetToolCalls(response) is { Count: > 0 } toolCalls; round++)
        {
            messages.Add(await RunToolCallsAsync(toolCalls, cancellationToken));
            response = await ChatAsync(messages, usage, cancellationToken);
        }

        return new ToolLoopResult(Name, messages, usage, stopwatch.Elapsed);
    }

    // One exchange with the model. The whole reply goes into the history, tool calls included:
    // the tool results sent next point back to those calls by CallId.
    // Each call reports only its own tokens, so they're added up for the whole loop.
    private async Task<ChatResponse> ChatAsync(List<ChatMessage> messages, UsageDetails usage, CancellationToken cancellationToken)
    {
        var response = await client.GetResponseAsync(messages, _options, cancellationToken);
        messages.AddMessages(response);
        if (response.Usage is not null)
        {
            usage.Add(response.Usage);
        }

        return response;
    }

    private static List<FunctionCallContent> GetToolCalls(ChatResponse response) =>
        [.. response.Messages.SelectMany(m => m.Contents).OfType<FunctionCallContent>()];

    // Runs every call from one response and returns all the results in a single Tool message.
    private async Task<ChatMessage> RunToolCallsAsync(List<FunctionCallContent> toolCalls, CancellationToken cancellationToken)
    {
        List<AIContent> results = [];
        foreach (var toolCall in toolCalls)
        {
            results.Add(await InvokeToolAsync(toolCall, cancellationToken));
        }

        return new ChatMessage(ChatRole.Tool, results);
    }

    // Errors go back to the model as the result text, so it can see what went wrong and try again.
    private async Task<FunctionResultContent> InvokeToolAsync(FunctionCallContent toolCall, CancellationToken cancellationToken)
    {
        if (!_toolsByName.TryGetValue(toolCall.Name, out var tool))
        {
            return new FunctionResultContent(toolCall.CallId, $"Error: {toolCall.Name} not found.");
        }

        try
        {
            var result = await tool.InvokeAsync(new AIFunctionArguments(toolCall.Arguments), cancellationToken);
            return new FunctionResultContent(toolCall.CallId, result);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return new FunctionResultContent(toolCall.CallId, $"Error: {ex.Message}") { Exception = ex };
        }
    }
}
