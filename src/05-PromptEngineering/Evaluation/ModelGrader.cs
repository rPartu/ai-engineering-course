using System.Text.Json;

using AiEngineeringCourse.PromptEngineering.Dataset;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.PromptEngineering.Evaluation;

// Model-based grading: another model call judges the output against the test case's criteria
// and the mandatory requirements, and explains its score.
internal static class ModelGrader
{
    public static async Task<GradingResult> GradeAsync(
        IChatClient client,
        TestCase testCase,
        string output,
        string taskDescription,
        string? extraCriteria)
    {
        // Extra criteria apply to every test case and are mandatory: missing one caps the score.
        var mandatory = string.IsNullOrWhiteSpace(extraCriteria)
            ? ""
            : $"""
                Mandatory requirements. If the output misses any of them, the score must be 3 or lower:
                <mandatory>
                {extraCriteria.Trim()}
                </mandatory>


                """;

        var prompt = $"""
            You are an expert evaluator. Grade the AI-generated output below.

            The AI was asked to perform this task:
            <task>
            {taskDescription}
            </task>

            With these inputs:
            <inputs>
            {string.Join('\n', testCase.PromptInputs.Select(i => $"{i.Key}: {i.Value}"))}
            </inputs>

            A good output meets these criteria:
            <criteria>
            {string.Join('\n', testCase.SolutionCriteria.Select(c => $"- {c}"))}
            </criteria>

            {mandatory}Output to grade:
            <output>
            {output}
            </output>

            List 1-3 key strengths and 1-3 key areas for improvement, explain your assessment concisely,
            then give a score from 1 (very poor) to 10 (perfect).
            """;

        // Temperature 0 keeps the grader steady: the same output should get the same score every run,
        // so score changes come from the prompt under test, not from the judge.
        var options = new ChatOptions { Temperature = 0 };
        var response = await client.GetResponseAsync<GradingResult>(prompt, JsonSerializerOptions.Web, options);
        return response.TryGetResult(out var grading)
            ? grading
            : new GradingResult([], [], $"Could not parse the grader's reply: {response.Text}", 0);
    }
}
