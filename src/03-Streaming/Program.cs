using AiEngineeringCourse.Infrastructure.AI;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Module 3: streaming.
// GetStreamingResponseAsync yields ChatResponseUpdate fragments as the model generates them.

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});
builder.AddOllamaChatClient();

using var host = builder.Build();
var client = host.Services.GetRequiredService<IChatClient>();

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

// Prints each fragment as it arrives, then rebuilds the full ChatResponse
// so callers get Text, Usage and FinishReason just like the non-streaming call.
async Task<ChatResponse> ChatStreaming(List<ChatMessage> messages)
{
    List<ChatResponseUpdate> updates = [];

    await foreach (var update in client.GetStreamingResponseAsync(messages, options))
    {
        Console.Write(update.Text);
        updates.Add(update);
    }
    Console.WriteLine();

    return updates.ToChatResponse();
}

AddMessage(ChatRole.User, "In one sentence, what is a system prompt for?");
var response = await ChatStreaming(history);
// Store only the answer text: qwen's reasoning can run to thousands of tokens,
// and sending it back fills Ollama's context window (FinishReason.Length, empty reply).
AddMessage(ChatRole.Assistant, response.Text);

AddMessage(ChatRole.User, "Can you explain it as if I were 5 years old?");
await ChatStreaming(history);

// TODO (course): time first token vs. total, and compare Ollama prompt reuse on the second turn.
