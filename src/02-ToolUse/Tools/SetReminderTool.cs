using System.ComponentModel;
using System.Globalization;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.Tools;

/// <summary>
/// The set_reminder tool: the function the model can call, plus its AIFunction.
/// It doesn't store anything yet: it confirms the reminder back to the model.
/// </summary>
public static class SetReminderTool
{
    public const string Name = "set_reminder";

    private const string Description = "Set a reminder that will notify the user at the given date and time.";
    private const string ContentDescription = "What the reminder is about, e.g. 'Doctor's appointment'.";
    private const string TimestampDescription = "When the reminder should go off, in ISO 8601 format, e.g. '2050-06-27T09:00:00'.";

    /// <param name="simulateFailure">
    /// When true, every call fails, to see how each tool loop reports a failing tool to the model.
    /// The model sees the same schema either way.
    /// </param>
    public static AIFunction GetTool(bool simulateFailure = false)
    {
        Func<string, DateTime, string> setReminder = simulateFailure ? SetReminderUnavailable : SetReminder;
        return AIFunctionFactory.Create(setReminder, Name, Description);
    }

    public static string SetReminder(
        [Description(ContentDescription)] string content,
        [Description(TimestampDescription)] DateTime timestamp)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("content must be provided", nameof(content));
        }

        return $"Reminder set for {timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}: {content}";
    }

    private static string SetReminderUnavailable(
        [Description(ContentDescription)] string content,
        [Description(TimestampDescription)] DateTime timestamp)
    {
        throw new InvalidOperationException("Reminder service unavailable.");
    }
}
