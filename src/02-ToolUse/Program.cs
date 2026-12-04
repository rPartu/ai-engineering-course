using AiEngineeringCourse.Infrastructure.AI;
using AiEngineeringCourse.ToolUse.Tools;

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

// TODO (course): tool functions - get_current_datetime (Tools/GetCurrentDateTimeTool), add_duration_to_datetime, set_reminder.
var tools = new[] { GetCurrentDateTimeTool.GetTool() }.ToDictionary(t => t.Name);

List<ChatMessage> messages = [];
messages.Add(new ChatMessage(ChatRole.User, "What is the exact time, formatted as HH:MM:SS?"));
var chatOptions = new ChatOptions
{
    Tools = [.. tools.Values]
};
// A small model can keep asking for tools, so cap the rounds like UseFunctionInvocation() does.
const int MaxToolRounds = 10;
var toolRounds = 0;

var response = await client.GetResponseAsync(messages, chatOptions);
messages.AddMessages(response);

while (response.Messages.Any(m => m.Contents.OfType<FunctionCallContent>().Any()) && toolRounds < MaxToolRounds)
{
    toolRounds++;
    var toolCalls = response.Messages.SelectMany(m => m.Contents).OfType<FunctionCallContent>();
    List<AIContent> functionResultContents = [];
    foreach (var toolCall in toolCalls)
    {
        // A tool call carries no text, so print the call itself: which tool and with what arguments.
        var arguments = string.Join(", ", (toolCall.Arguments ?? new Dictionary<string, object?>()).Select(a => $"{a.Key}={a.Value}"));
        Console.WriteLine($"Tool call: {toolCall.Name}({arguments})");

        if (!tools.TryGetValue(toolCall.Name, out var tool))
        {
            functionResultContents.Add(new FunctionResultContent(toolCall.CallId, $"Error: {toolCall.Name} not found."));
            continue;
        }

        try
        {
            var result = await tool.InvokeAsync(new AIFunctionArguments(toolCall.Arguments));
            functionResultContents.Add(new FunctionResultContent(toolCall.CallId, result));
        }
        catch (Exception ex)
        {
            functionResultContents.Add(new FunctionResultContent(toolCall.CallId, $"Error: {ex.Message}") { Exception = ex });
        }
    }

    messages.Add(new ChatMessage(ChatRole.Tool, functionResultContents));

    response = await client.GetResponseAsync(messages, chatOptions);
    messages.AddMessages(response);
}

if (toolRounds == MaxToolRounds)
{
    Console.WriteLine($"Stopped after {MaxToolRounds} tool rounds without a final answer.");
}

Console.WriteLine($"Model response: {response.Text}");

// TODO (course): multiple tools - the full reminder flow, then compare with UseFunctionInvocation().
// TODO (course): fine-grained tool calling, text edit tool, web search tool.
