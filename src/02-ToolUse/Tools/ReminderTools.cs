using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.Tools;

/// <summary>
/// The reminder assistant's tools, in one list, so both tool loops offer the model exactly the same tools.
/// </summary>
public static class ReminderTools
{
    public static IReadOnlyList<AIFunction> Create(bool simulateReminderFailure = false) =>
    [
        GetCurrentDateTimeTool.GetTool(),
        AddDurationToDateTimeTool.GetTool(),
        SetReminderTool.GetTool(simulateReminderFailure),
    ];
}
