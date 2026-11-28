using Microsoft.Extensions.AI;
using OllamaSharp;

namespace AiEngineeringCourse.Infrastructure.AI;

/// <summary>
/// The single place every module gets its IChatClient from.
/// Swap the model (or, later, the provider) here and every module follows.
/// </summary>
public static class ChatClientFactory
{
    public static IChatClient Create(string? model = null)
    {
        var endpoint = Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434";
        var modelId = model ?? Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "llama3.2";

        IChatClient inner = new OllamaApiClient(new Uri(endpoint), modelId);

        return new ChatClientBuilder(inner)
            .Build();
    }
}
