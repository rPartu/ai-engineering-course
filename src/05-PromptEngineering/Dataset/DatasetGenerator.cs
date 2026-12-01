using System.Text.Encodings.Web;
using System.Text.Json;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.PromptEngineering.Dataset;

// Generates the eval dataset with the model. Run once with --GenerateDataset=true,
// review the output and paste it into dataset.json; every evaluation then reuses that file.
internal static class DatasetGenerator
{
    public static async Task<string> GenerateAsync(
        IChatClient client,
        string taskDescription,
        IReadOnlyDictionary<string, string> promptInputsSpec,
        int numCases)
    {
        var inputs = string.Join('\n', promptInputsSpec.Select(i => $"  * {i.Key}: {i.Value}"));
        var prompt = $"""
            Generate {numCases} test cases for evaluating a prompt.

            The prompt performs this task:
            {taskDescription}

            Each test case has:
            * scenario: one sentence describing the situation the test case covers.
            * promptInputs: a value for each of these keys, using exactly these key names:
            {inputs}
            * solutionCriteria: 1 to 4 short, checkable statements a good output for this case meets.

            Make the test cases realistic and varied, including at least one less common situation.
            Keep every input value short.
            """;

        // Structured output: Ollama can only produce JSON that matches List<TestCase>.
        var response = await client.GetResponseAsync<List<TestCase>>(prompt, JsonSerializerOptions.Web);
        if (!response.TryGetResult(out var dataset))
        {
            throw new InvalidOperationException($"Could not parse the generated dataset: {response.Text}");
        }

        // The schema can't force the dictionary's key names, so check the model used the right ones.
        foreach (var testCase in dataset)
        {
            var missing = promptInputsSpec.Keys.Where(k => !testCase.PromptInputs.ContainsKey(k)).ToList();
            if (missing.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Test case '{testCase.Scenario}' is missing inputs: {string.Join(", ", missing)}. Try generating again.");
            }
        }

        return JsonSerializer.Serialize(dataset, IndentedJson);
    }

    // Relaxed escaping keeps quotes readable when the dataset is pasted into dataset.json.
    private static readonly JsonSerializerOptions IndentedJson = new(JsonSerializerOptions.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };
}
