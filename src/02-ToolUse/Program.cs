using AiEngineeringCourse.Infrastructure.AI;
using AiEngineeringCourse.ToolUse.Reporting;
using AiEngineeringCourse.ToolUse.ToolLoops;
using AiEngineeringCourse.ToolUse.Tools;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Module 2: tool use.
// A reminder assistant with three tools: get the current date and time, add a duration to a date,
// and set a reminder. The same prompt runs through two tool loops, and the results are compared:
//   ManualToolLoop          the loop written by hand
//   FunctionInvocationLoop  the same loop run by Microsoft.Extensions.AI's UseFunctionInvocation()
//
//   dotnet run --project src/02-ToolUse
//   dotnet run --project src/02-ToolUse -- --Prompt="What time is it?"
//   dotnet run --project src/02-ToolUse -- --SimulateReminderFailure=true     set_reminder always fails
//   dotnet run --project src/02-ToolUse -- --SimulateReminderFailure=true --IncludeDetailedErrors=true

const string DefaultPrompt = "Set a reminder for my doctor's appointment. It's 177 days after Jan 1st, 2050.";
const int MaxToolRounds = 10;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});
builder.AddOllamaChatClient();

using var host = builder.Build();
var client = host.Services.GetRequiredService<IChatClient>();

var prompt = builder.Configuration["Prompt"] ?? DefaultPrompt;
var tools = ReminderTools.Create(simulateReminderFailure: builder.Configuration.GetValue<bool>("SimulateReminderFailure"));
var includeDetailedErrors = builder.Configuration.GetValue<bool>("IncludeDetailedErrors");

// Each loop starts from a fresh conversation holding only the prompt, so neither sees the other's history.
ToolLoopResult[] results =
[
    await new ManualToolLoop(client, tools, MaxToolRounds).RunAsync(prompt),
    await new FunctionInvocationLoop(client, tools, MaxToolRounds, includeDetailedErrors).RunAsync(prompt),
];

Console.WriteLine($"Prompt: {prompt}");
Console.WriteLine();
foreach (var result in results)
{
    ConsoleReport.PrintTranscript(result);
}

ConsoleReport.PrintComparison(results);

// Not covered here: the course's fine-grained tool calling, text editor tool and web search tool are
// Claude API features with no Ollama equivalent.
