namespace AiEngineeringCourse.PromptEngineering.Prompts;

// One iteration of the prompt under test.
// Build turns a test case's inputs into the user message; Instructions is an optional system prompt.
internal sealed record PromptVersion(
    string Name,
    string Description,
    Func<IReadOnlyDictionary<string, string>, string> Build,
    string? Instructions = null);
