using AiEngineeringCourse.Infrastructure.AI;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Module 2: tool use.
// Project: a reminder assistant ("Set a reminder for my doctor's appointment. It's a week from Thursday.")
// with three tools: get the current date and time, add a duration to a date, and set a reminder.

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});
builder.AddOllamaChatClient();

using var host = builder.Build();
var client = host.Services.GetRequiredService<IChatClient>();

List<ChatMessage> history = [];

// TODO (course): tool functions - get_current_datetime, add_duration_to_datetime, set_reminder.
// TODO (course): tool schemas - describe each tool to the model (ChatOptions.Tools).
// TODO (course): handling message blocks - read the FunctionCallContent the model returns.
// TODO (course): sending tool results - run the tool and reply with FunctionResultContent.
// TODO (course): multi-turn - write the tool loop by hand until the model stops asking for tools.
// TODO (course): multiple tools - the full reminder flow, then compare with UseFunctionInvocation().
// TODO (course): fine-grained tool calling, text edit tool, web search tool.
