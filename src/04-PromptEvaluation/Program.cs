using System.Text.Json;

using AiEngineeringCourse.Infrastructure.AI;
using AiEngineeringCourse.PromptEvaluation;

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
    Console.WriteLine($"Score: {result.Score}");
    Console.WriteLine();
}

// TODO (course): report the average score and compare prompt versions.

async Task<EvalResult> RunTestCaseAsync(TestCase testCase)
{
    var promptOutput = await RunPromptAsync(testCase);
    return new EvalResult(testCase, promptOutput, GradeOutput(promptOutput, testCase));
}

async Task<string> RunPromptAsync(TestCase testCase)
{
    var prompt = $"""
        Please solve the following task:

        {testCase.Task}
        """;

    var response = await client.GetResponseAsync(prompt);
    return response.Text;
}

// TODO (course): grade each output — model-based grader and code-based checks.
static int GradeOutput(string promptOutput, TestCase testCase)
{
    return 10;
}

internal sealed record TestCase(string Task);

internal sealed record EvalResult(TestCase TestCase, string PromptOutput, int Score);
