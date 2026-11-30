using System.Text.Encodings.Web;
using System.Text.Json;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.PromptEvaluation.Dataset;

// Generates the eval dataset with the model. Run once with --GenerateDataset=true,
// review the output and paste it into dataset.json; the eval itself then reuses that file.
internal static class DatasetGenerator
{
    private const string Prompt = """
        I need test cases for evaluating a prompt that writes small pieces of code for AWS work.
        Each test case is a task whose answer is exactly one of: a C# method, a JSON object, or a regular expression.

        Rules:
        * Each task must be solvable with a short answer, a few lines at most.
        * Mix the three answer types.
        * Each task says what needs to be written.
        * Each task's format is the answer type it expects: csharp, json or regex.

        Write 3 tasks.
        """;

    public static async Task<string> GenerateAsync(IChatClient client)
    {
        // GetResponseAsync<T> sends the JSON schema of List<TestCase> as the response format,
        // so Ollama can only produce a matching array: no code fences, no truncated objects.
        var response = await client.GetResponseAsync<List<TestCase>>(Prompt, JsonSerializerOptions.Web);

        return JsonSerializer.Serialize(response.Result, IndentedJson);
    }

    // Relaxed escaping keeps quotes and backticks readable for pasting into dataset.json.
    private static readonly JsonSerializerOptions IndentedJson = new(JsonSerializerOptions.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };
}
