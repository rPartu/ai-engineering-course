using System.Diagnostics;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.ToolLoops;

/// <summary>
/// The same loop, run by Microsoft.Extensions.AI: UseFunctionInvocation() wraps the client in a
/// FunctionInvokingChatClient, which calls the tools and sends their results back until the model answers.
/// </summary>
public sealed class FunctionInvocationLoop
{
    public const string Name = "UseFunctionInvocation()";

    private readonly IChatClient _client;
    private readonly ChatOptions _options;

    /// <param name="includeDetailedErrors">
    /// Off by default in Microsoft.Extensions.AI: a failing tool's exception message is not sent to the model,
    /// only a generic error. Turn it on only when exception messages are safe for the model to see.
    /// </param>
    public FunctionInvocationLoop(IChatClient client, IReadOnlyList<AIFunction> tools, int maxToolRounds, bool includeDetailedErrors)
    {
        // The wrapper isn't disposed here: disposing it would dispose the host's client too.
        _client = client.AsBuilder()
            .UseFunctionInvocation(configure: invoker =>
            {
                invoker.MaximumIterationsPerRequest = maxToolRounds;
                invoker.IncludeDetailedErrors = includeDetailedErrors;
            })
            .Build();
        _options = new ChatOptions { Tools = [.. tools] };
    }

    public async Task<ToolLoopResult> RunAsync(string prompt, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        List<ChatMessage> messages = [new(ChatRole.User, prompt)];

        // One call: the tool calls, tool results and final answer all come back in response.Messages,
        // and response.Usage already adds up the tokens of every model call made along the way.
        var response = await _client.GetResponseAsync(messages, _options, cancellationToken);
        messages.AddMessages(response);

        return new ToolLoopResult(Name, messages, response.Usage ?? new UsageDetails(), stopwatch.Elapsed);
    }
}
