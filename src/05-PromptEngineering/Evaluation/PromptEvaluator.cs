using AiEngineeringCourse.PromptEngineering.Dataset;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.PromptEngineering.Evaluation;

// A reusable version of module 4's eval pipeline: it knows nothing about meal plans.
// The prompt under test comes in as a function, the dataset describes its own inputs and criteria.
internal sealed class PromptEvaluator(IChatClient client, int maxConcurrentTasks = 3)
{
    public async Task<EvalReport> RunEvaluationAsync(
        Func<IReadOnlyDictionary<string, string>, Task<string>> runPrompt,
        IReadOnlyList<TestCase> dataset,
        string taskDescription,
        string? extraCriteria = null)
    {
        // Limits how many test cases hit the model at once; a local Ollama slows down quickly past a few.
        using var throttle = new SemaphoreSlim(maxConcurrentTasks);

        // WhenAll returns the results in dataset order.
        var results = await Task.WhenAll(dataset.Select(async testCase =>
        {
            await throttle.WaitAsync();
            try
            {
                var output = await runPrompt(testCase.PromptInputs);
                var grading = await ModelGrader.GradeAsync(client, testCase, output, taskDescription, extraCriteria);
                return new EvalResult(testCase, output, grading);
            }
            finally
            {
                throttle.Release();
            }
        }));

        return new EvalReport(results);
    }
}
