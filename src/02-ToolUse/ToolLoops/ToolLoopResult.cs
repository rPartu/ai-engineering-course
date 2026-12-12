using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.ToolLoops;

/// <summary>
/// What one tool loop did with a prompt: the whole conversation, the tokens it used across every model call,
/// and how long it took. Both loops return this, so they can be compared side by side.
/// </summary>
public sealed record ToolLoopResult(
    string LoopName,
    IReadOnlyList<ChatMessage> Messages,
    UsageDetails Usage,
    TimeSpan Elapsed)
{
    /// <summary>The last assistant message only. ChatResponse.Text joins every assistant message instead.</summary>
    public string FinalAnswer => Messages.LastOrDefault(m => m.Role == ChatRole.Assistant)?.Text ?? string.Empty;

    /// <summary>Each model call adds one assistant message: a tool request or the final answer.</summary>
    public int ModelCalls => Messages.Count(m => m.Role == ChatRole.Assistant);

    public IReadOnlyList<FunctionCallContent> ToolCalls => [.. Contents<FunctionCallContent>()];

    public int FailedToolCalls => Contents<FunctionResultContent>().Count(r => r.Exception is not null);

    /// <summary>True when the loop hit its round limit while the model was still asking for tools.</summary>
    public bool StoppedAtRoundLimit => Messages.Count > 0 && Messages[^1].Contents.OfType<FunctionCallContent>().Any();

    private IEnumerable<T> Contents<T>() where T : AIContent => Messages.SelectMany(m => m.Contents).OfType<T>();
}
