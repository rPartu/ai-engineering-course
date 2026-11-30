using System.Text.Json;

using AiEngineeringCourse.Infrastructure.AI;
using AiEngineeringCourse.PromptEvaluation.Dataset;
using AiEngineeringCourse.PromptEvaluation.Grading;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Module 4: prompt evaluation.
// Run a prompt over a dataset of test cases, grade each output, and average the scores
// so prompt changes can be compared by number instead of by eye.

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});
builder.AddOllamaChatClient();

using var host = builder.Build();
var client = host.Services.GetRequiredService<IChatClient>();

if (builder.Configuration.GetValue<bool>("GenerateDataset"))
{
    // dotnet run --project src/04-PromptEvaluation -- --GenerateDataset=true
    Console.WriteLine(await DatasetGenerator.GenerateAsync(client));
    return;
}

var dataset = JsonSerializer.Deserialize<List<TestCase>>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "dataset.json")),
    JsonSerializerOptions.Web) ?? [];

// Run every test case concurrently; WhenAll returns the results in dataset order.
var results = await Task.WhenAll(dataset.Select(RunTestCaseAsync));

foreach (var result in results)
{
    Console.WriteLine($"Test case: {result.TestCase.Task}");
    Console.WriteLine($"Prompt output: {result.PromptOutput}");
    Console.WriteLine($"Reasoning: {result.Grading.Reasoning}");
    Console.WriteLine($"Strengths: {string.Join(", ", result.Grading.Strengths)}");
    Console.WriteLine($"Weaknesses: {string.Join(", ", result.Grading.Weaknesses)}");
    Console.WriteLine($"Model score: {result.ModelScore}, code score: {result.CodeScore}, score: {result.Score}");
    Console.WriteLine();
}

var averageScore = results.Average(r => r.Score);
Console.WriteLine($"Average score: {averageScore}");

// TODO (course): report the average score and compare prompt versions.

async Task<EvalResult> RunTestCaseAsync(TestCase testCase)
{
    var promptOutput = await RunPromptAsync(testCase);
    var grading = await ModelGrader.GradeAsync(client, testCase, promptOutput);
    var codeScore = CodeGraders.Grade(promptOutput, testCase.Format);
    return new EvalResult(testCase, promptOutput, grading, codeScore);
}

async Task<string> RunPromptAsync(TestCase testCase)
{
    var prompt = $"""
        Please solve the following task and try to be as concise as possible. Only return the answer, no explanations.
        Answer with {Describe(testCase.Format)} only.

        {testCase.Task}
        """;

    var response = await client.GetResponseAsync(prompt);
    return response.Text;
}

static string Describe(SolutionFormat format) => format switch
{
    SolutionFormat.CSharp => "C# code",
    SolutionFormat.Json => "a JSON object",
    SolutionFormat.Regex => "a regular expression pattern",
    _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unknown solution format."),
};

// The final score averages the model grade (is it right?) and the code grade (does it parse?).
internal sealed record EvalResult(TestCase TestCase, string PromptOutput, GradingResult Grading, int CodeScore)
{
    public int ModelScore => Grading.Score;

    public double Score => (ModelScore + CodeScore) / 2.0;
}
