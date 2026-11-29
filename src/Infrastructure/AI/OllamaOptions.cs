namespace AiEngineeringCourse.Infrastructure.AI;

/// <summary>
/// Settings for the local Ollama server, bound from the "Ollama" configuration section.
/// </summary>
public sealed class OllamaOptions
{
    public const string SectionName = "Ollama";

    public Uri? Endpoint { get; set; }

    public string? Model { get; set; }
}
