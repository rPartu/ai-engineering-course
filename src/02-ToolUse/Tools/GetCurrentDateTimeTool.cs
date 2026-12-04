using System.ComponentModel;
using System.Globalization;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.ToolUse.Tools;

/// <summary>
/// The get_current_datetime tool: the function the model can call, plus its AIFunction.
/// AIFunctionFactory builds the JSON schema from the method's parameters and [Description] attributes.
/// </summary>
public static class GetCurrentDateTimeTool
{
    public const string Name = "get_current_datetime";

    public static AIFunction GetTool()
    {
        return AIFunctionFactory.Create(
            GetCurrentDateTime,
            Name,
            "Get the current date and time in a specified format.");
    }

    public static string GetCurrentDateTime(
        [Description("The .NET format string for the date and time, e.g. 'yyyy-MM-dd HH:mm:ss'.")] string dateTimeFormat = "yyyy-MM-dd HH:mm:ss")
    {
        if (string.IsNullOrWhiteSpace(dateTimeFormat))
        {
            throw new ArgumentException("dateTimeFormat must be provided", nameof(dateTimeFormat));
        }

        return DateTime.Now.ToString(dateTimeFormat, CultureInfo.InvariantCulture);
    }
}
