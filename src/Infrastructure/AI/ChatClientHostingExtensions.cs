using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

using OllamaSharp;

namespace AiEngineeringCourse.Infrastructure.AI;

/// <summary>
/// The single place every module gets its IChatClient from.
/// Swap the model (or, later, the provider) here and every module follows.
/// </summary>
public static class ChatClientHostingExtensions
{
    public static IHostApplicationBuilder AddOllamaChatClient(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddOptions<OllamaOptions>()
            .Bind(builder.Configuration.GetSection(OllamaOptions.SectionName))
            .Validate(o => o.Endpoint is not null, "Ollama:Endpoint is required.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Model), "Ollama:Model is required.")
            .ValidateOnStart();

        builder.Services.AddChatClient(services =>
        {
            var options = services.GetRequiredService<IOptions<OllamaOptions>>().Value;
            return new OllamaApiClient(options.Endpoint!, options.Model!);
        })
        // Thinking models (qwen3.5) can spend Ollama's whole token budget reasoning and return
        // an empty answer, so thinking is off unless a request sets ChatOptions.Reasoning itself.
        .ConfigureOptions(chatOptions => chatOptions.Reasoning ??= new ReasoningOptions { Effort = ReasoningEffort.None });

        return builder;
    }
}
