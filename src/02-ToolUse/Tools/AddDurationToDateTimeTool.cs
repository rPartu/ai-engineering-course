using System.ComponentModel;
using System.Globalization;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.Tools;

/// <summary>
/// The add_duration_to_datetime tool: the function the model can call, plus its AIFunction.
/// The duration is plain whole numbers (days, hours, minutes) rather than a TimeSpan: models tend to send
/// ISO 8601 durations such as "P177D", which System.Text.Json can't read into a TimeSpan.
/// </summary>
public static class AddDurationToDateTimeTool
{
    public const string Name = "add_duration_to_datetime";

    public static AIFunction GetTool()
    {
        return AIFunctionFactory.Create(
            AddDurationToDateTime,
            Name,
            "Add a duration, in days, hours and minutes, to a date and time.");
    }

    public static string AddDurationToDateTime(
        [Description("The date and time to add the duration to, in ISO 8601 format, e.g. '2050-01-01T00:00:00'.")] DateTime dateTime,
        [Description("Number of days to add, e.g. 177. Can be negative.")] int days = 0,
        [Description("Number of hours to add. Can be negative.")] int hours = 0,
        [Description("Number of minutes to add. Can be negative.")] int minutes = 0)
    {
        return dateTime
            .AddDays(days)
            .AddHours(hours)
            .AddMinutes(minutes)
            .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    }
}
