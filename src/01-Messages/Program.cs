using AiEngineeringCourse.Infrastructure.AI;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Module 1: messages and structured outputs.

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});
builder.AddOllamaChatClient();

using var host = builder.Build();
var client = host.Services.GetRequiredService<IChatClient>();

// The system prompt goes in ChatOptions.Instructions, not in the history,
// so the history holds only the user/assistant turns.
var options = new ChatOptions
{
    Instructions = "Respond in catalan.",
    Temperature = 1f,
};

List<ChatMessage> history = [];

void AddMessage(ChatRole role, string text)
{
    history.Add(new ChatMessage(role, text));
}

Task<ChatResponse> Chat(List<ChatMessage> messages)
{
    return client.GetResponseAsync(messages, options);
}

AddMessage(ChatRole.User, "In one sentence, what is a system prompt for?");
var response = await Chat(history);
Console.WriteLine(response.Text);
// Store only the answer text: qwen's reasoning can run to thousands of tokens,
// and sending it back fills Ollama's context window (FinishReason.Length, empty reply).
AddMessage(ChatRole.Assistant, response.Text);

AddMessage(ChatRole.User, "Can you explain it as if I were 5 years old?");
var yearsOldResponse = await Chat(history);
Console.WriteLine(yearsOldResponse.Text);

// TODO (course): structured output — client.GetResponseAsync<T>(...) into a record.
