using System.ComponentModel;
using System.Globalization;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.Tools;

/// <summary>
/// The set_reminder tool: the function the model can call, plus its AIFunction.
/// It doesn't store anything yet: it prints the reminder and confirms it to the model.
/// </summary>
public static class SetReminderTool
{
    public const string Name = "set_reminder";

    public static AIFunction GetTool()
    {
        return AIFunctionFactory.Create(
            SetReminder,
            Name,
            "Set a reminder that will notify the user at the given date and time.");
    }

    public static string SetReminder(
        [Description("What the reminder is about, e.g. 'Doctor's appointment'.")] string content,
        [Description("When the reminder should go off, as a date and time.")] DateTime timestamp)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("content must be provided", nameof(content));
        }

        var confirmation = $"Reminder set for {timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}: {content}";
        Console.WriteLine(confirmation);
        return confirmation;
    }
}
