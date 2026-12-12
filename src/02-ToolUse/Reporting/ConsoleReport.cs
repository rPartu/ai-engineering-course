using System.Globalization;

using AiEngineeringCourse.ToolUse.ToolLoops;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.Reporting;

/// <summary>
/// Prints what each tool loop did, then a table comparing them.
/// </summary>
public static class ConsoleReport
{
    private const int LabelWidth = 20;
    private const int ColumnWidth = 26;

    /// <summary>
    /// The whole conversation, tool calls and results included. Those carry no text, so printing only
    /// message.Text would show them as blank lines.
    /// </summary>
    public static void PrintTranscript(ToolLoopResult result)
    {
        Console.WriteLine($"=== {result.LoopName} ===");
        foreach (var message in result.Messages)
        {
            foreach (var content in message.Contents)
            {
                Console.WriteLine(Describe(message.Role, content));
            }
        }

        if (result.StoppedAtRoundLimit)
        {
            Console.WriteLine("(Stopped at the round limit while the model was still asking for tools.)");
        }

        Console.WriteLine();
    }

    public static void PrintComparison(IReadOnlyList<ToolLoopResult> results)
    {
        Console.WriteLine("=== Comparison ===");
        PrintRow(string.Empty, results.Select(r => r.LoopName));
        PrintRow("Model calls", results.Select(r => Number(r.ModelCalls)));
        PrintRow("Tool calls", results.Select(r => Number(r.ToolCalls.Count)));
        PrintRow("Failed tool calls", results.Select(r => Number(r.FailedToolCalls)));
        PrintRow("Input tokens", results.Select(r => Number(r.Usage.InputTokenCount)));
        PrintRow("Output tokens", results.Select(r => Number(r.Usage.OutputTokenCount)));
        PrintRow("Total tokens", results.Select(r => Number(r.Usage.TotalTokenCount)));
        PrintRow("Time", results.Select(r => $"{r.Elapsed.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture)} s"));
        PrintRow("Finished", results.Select(r => r.StoppedAtRoundLimit ? "no, round limit" : "yes"));
    }

    private static string Describe(ChatRole role, AIContent content) => content switch
    {
        TextContent text => $"{role}: {text.Text}",
        FunctionCallContent call => $"  -> {call.Name}({FormatArguments(call.Arguments)})",
        FunctionResultContent result => $"  <- {result.Result}",
        _ => $"{role}: [{content.GetType().Name}]",
    };

    private static string FormatArguments(IDictionary<string, object?>? arguments) =>
        arguments is null ? string.Empty : string.Join(", ", arguments.Select(a => $"{a.Key}={a.Value}"));

    private static string Number(long? value) => value?.ToString("N0", CultureInfo.InvariantCulture) ?? "-";

    private static void PrintRow(string label, IEnumerable<string> values) =>
        Console.WriteLine(label.PadRight(LabelWidth) + string.Concat(values.Select(v => v.PadRight(ColumnWidth))));
}
