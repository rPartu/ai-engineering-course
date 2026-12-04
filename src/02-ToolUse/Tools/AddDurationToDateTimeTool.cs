using System.ComponentModel;
using System.Globalization;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.Tools;

/// <summary>
/// The get_current_datetime tool: the function the model can call, plus its AIFunction.
/// AIFunctionFactory builds the JSON schema from the method's parameters and [Description] attributes.
/// </summary>
public static class AddDurationToDateTimeTool
{
    public const string Name = "add_duration_to_datetime";

    public static AIFunction GetTool()
    {
        return AIFunctionFactory.Create(
            AddDurationToDateTime,
            Name,
            "Add a duration to a date and time.");
    }

    public static string AddDurationToDateTime(
        [Description("The date and time to add the duration to.")] DateTime dateTime,
        [Description("The duration to add, in days, hours, minutes, and seconds.")] TimeSpan duration)
    {
        return dateTime.Add(duration).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    }
}
