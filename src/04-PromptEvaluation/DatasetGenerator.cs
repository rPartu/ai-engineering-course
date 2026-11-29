using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.PromptEvaluation;

// Generates the eval dataset with the model. Run once with --GenerateDataset=true,
// review the output and paste it into dataset.json; the eval itself then reuses that file.
internal static class DatasetGenerator
{
    private const string Prompt = """
        I need test cases for evaluating a prompt that writes small pieces of code for AWS work.
        Each test case is a task whose answer is exactly one of: a Python function, a JSON object, or a regular expression.

        Rules:
        * Each task must be solvable with a short answer, a few lines at most.
        * Mix the three answer types.
        * Reply with a JSON array only, one object per task, in this shape:

        ```json
        [
          { "task": "What needs to be written" }
        ]
        ```

        Write 3 tasks.
        """;

    public static async Task<string> GenerateAsync(IChatClient client)
    {
        // Prefill the assistant turn with an opening fence and stop on the closing one,
        // so the reply is just the JSON array. Ollama models may not honour the prefill.
        List<ChatMessage> messages =
        [
            new(ChatRole.User, Prompt),
            new(ChatRole.Assistant, "```json"),
        ];

        var options = new ChatOptions
        {
            StopSequences = ["```"],
        };

        var response = await client.GetResponseAsync(messages, options);
        return response.Text;
    }
}
