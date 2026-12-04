using AiEngineeringCourse.Infrastructure.AI;
using AiEngineeringCourse.ToolUse.Tools;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Module 2: tool use.
// Project: a reminder assistant ("Set a reminder for my doctor's appointment. It's 177 days after Jan 1st, 2050.")
// with three tools: get the current date and time, add a duration to a date, and set a reminder.

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});
builder.AddOllamaChatClient();

using var host = builder.Build();
var client = host.Services.GetRequiredService<IChatClient>();

// TODO (course): tool functions - get_current_datetime (Tools/GetCurrentDateTimeTool), add_duration_to_datetime, set_reminder (Tools/SetReminderTool).
var tools = new[] { GetCurrentDateTimeTool.GetTool(), AddDurationToDateTimeTool.GetTool(), SetReminderTool.GetTool() }.ToDictionary(t => t.Name);

var chatOptions = new ChatOptions
{
    Tools = [.. tools.Values]
};

// A small model can keep asking for tools, so cap the rounds like UseFunctionInvocation() does.
const int MaxToolRounds = 10;

List<ChatMessage> messages = [];

var answer = await AskAsync("Set a reminder for my doctor's appointment. It's 177 days after Jan 1st, 2050");
Console.WriteLine($"Model response: {answer}");

// TODO (course): multiple tools - the full reminder flow, then compare with UseFunctionInvocation().
// TODO (course): fine-grained tool calling, text edit tool, web search tool.

// The tool loop: send the question, run the tools the model asks for, send the results back,
// and repeat until the model answers without asking for a tool.
async Task<string> AskAsync(string question)
{
    messages.Add(new ChatMessage(ChatRole.User, question));
    var response = await ChatAsync();

    var toolRounds = 0;
    List<FunctionCallContent> toolCalls;
    while ((toolCalls = GetToolCalls(response)).Count > 0 && toolRounds < MaxToolRounds)
    {
        toolRounds++;
        messages.Add(await RunToolCallsAsync(toolCalls));
        response = await ChatAsync();
    }

    if (toolCalls.Count > 0)
    {
        Console.WriteLine($"Stopped after {MaxToolRounds} tool rounds without a final answer.");
    }

    return response.Text;
}

// One exchange with the model. The whole reply goes into the history, tool calls included:
// the tool results sent next point back to those calls by CallId.
async Task<ChatResponse> ChatAsync()
{
    var response = await client.GetResponseAsync(messages, chatOptions);
    messages.AddMessages(response);
    return response;
}

static List<FunctionCallContent> GetToolCalls(ChatResponse response)
{
    return [.. response.Messages.SelectMany(m => m.Contents).OfType<FunctionCallContent>()];
}

// Runs every call from one response and returns all the results in a single Tool message.
async Task<ChatMessage> RunToolCallsAsync(List<FunctionCallContent> toolCalls)
{
    List<AIContent> results = [];
    foreach (var toolCall in toolCalls)
    {
        PrintToolCall(toolCall);
        results.Add(await InvokeToolAsync(toolCall));
    }

    return new ChatMessage(ChatRole.Tool, results);
}

// Errors go back to the model as the result text, so it can see what went wrong and try again.
async Task<FunctionResultContent> InvokeToolAsync(FunctionCallContent toolCall)
{
    if (!tools.TryGetValue(toolCall.Name, out var tool))
    {
        return new FunctionResultContent(toolCall.CallId, $"Error: {toolCall.Name} not found.");
    }

    try
    {
        var result = await tool.InvokeAsync(new AIFunctionArguments(toolCall.Arguments));
        return new FunctionResultContent(toolCall.CallId, result);
    }
    catch (Exception ex)
    {
        return new FunctionResultContent(toolCall.CallId, $"Error: {ex.Message}") { Exception = ex };
    }
}

// A tool call carries no text, so print the call itself: which tool and with what arguments.
static void PrintToolCall(FunctionCallContent toolCall)
{
    var arguments = string.Join(", ", (toolCall.Arguments ?? new Dictionary<string, object?>()).Select(a => $"{a.Key}={a.Value}"));
    Console.WriteLine($"Tool call: {toolCall.Name}({arguments})");
}
