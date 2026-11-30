using System.Text.Json;

using Microsoft.Extensions.AI;

namespace AiEngineeringCourse.PromptEvaluation;

// Model-based grader: asks the model whether the output actually solves the task.
// It complements the code graders, which only check that the output parses.
internal static class ModelGrader
{
    public static async Task<GradingResult> GradeAsync(IChatClient client, TestCase testCase, string output)
    {
        var prompt = $"""
            Grade the output below for the given task.

            Task:
            {testCase.Task}

            Output:
            {output}

            List 1-3 key strengths and 1-3 key areas for improvement, explain your assessment concisely,
            then give a score from 1 (completely wrong) to 10 (perfect).
            """;

        // GetResponseAsync<T> sends GradingResult's JSON schema as the response format, and Ollama
        // constrains generation to match it, so the reply is valid JSON instead of text we hope parses.
        var response = await client.GetResponseAsync<GradingResult>(prompt, JsonSerializerOptions.Web);

        return response.TryGetResult(out var grading)
            ? grading
            : new GradingResult([], [], $"Could not parse the grader's reply: {response.Text}", 0);
    }
}

// Score comes last so the model writes its reasoning before it commits to a number.
internal sealed record GradingResult(string[] Strengths, string[] Weaknesses, string Reasoning, int Score);
