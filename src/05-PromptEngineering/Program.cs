using System.Text.Json;

using AiEngineeringCourse.Infrastructure.AI;
using AiEngineeringCourse.PromptEngineering.Dataset;
using AiEngineeringCourse.PromptEngineering.Evaluation;
using AiEngineeringCourse.PromptEngineering.Prompts;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// Module 5: prompt engineering.
// Write a prompt, evaluate it, apply a technique, evaluate again. Each technique is a new
// version in MealPlanPrompts, and MealPlanTask says what they are graded on.
// This program scores the versions on the same dataset.
//
//   dotnet run --project src/05-PromptEngineering                       every version, compared
//   dotnet run --project src/05-PromptEngineering -- --Prompt=v1        one version, in detail
//   dotnet run --project src/05-PromptEngineering -- --Runs=3           repeat to see how much scores vary
//   dotnet run --project src/05-PromptEngineering -- --GenerateDataset=true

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
    // Prints the dataset; review it and paste it into dataset.json.
    Console.WriteLine(await DatasetGenerator.GenerateAsync(client, MealPlanTask.Description, MealPlanTask.PromptInputsSpec, numCases: 3));
    return;
}

var dataset = JsonSerializer.Deserialize<List<TestCase>>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "dataset.json")),
    JsonSerializerOptions.Web) ?? [];

var selected = builder.Configuration["Prompt"];
var versions = selected is null
    ? MealPlanPrompts.All
    : MealPlanPrompts.All.Where(v => v.Name.Equals(selected, StringComparison.OrdinalIgnoreCase)).ToList();

if (versions.Count == 0)
{
    Console.WriteLine($"Unknown prompt version '{selected}'. Available: {string.Join(", ", MealPlanPrompts.All.Select(v => v.Name))}");
    return;
}

// The prompt's outputs differ from run to run, so one run can make a version look better or worse
// than it is. Repeat the eval to see the spread: if two versions' ranges overlap, the gap isn't real yet.
var runs = Math.Max(1, builder.Configuration.GetValue("Runs", 1));

var evaluator = new PromptEvaluator(client, maxConcurrentTasks: 3);
var reports = new List<(PromptVersion Version, List<EvalReport> Runs)>();
foreach (var version in versions)
{
    var versionRuns = new List<EvalReport>();
    for (var run = 1; run <= runs; run++)
    {
        Console.WriteLine($"Evaluating {version.Name} (run {run}/{runs}): {version.Description}...");
        versionRuns.Add(await evaluator.RunEvaluationAsync(
            inputs => RunPromptAsync(version, inputs),
            dataset,
            MealPlanTask.Description,
            MealPlanTask.ExtraCriteria));
    }

    reports.Add((version, versionRuns));

    // The full outputs are long, so only show them when looking at a single version and run.
    if (versions.Count == 1 && runs == 1)
    {
        PrintDetails(versionRuns[0]);
    }
}

Console.WriteLine();
Console.WriteLine($"{"Version",-8} {"Average",8} {"Range",10} {"Pass rate",10}  Description");
foreach (var (version, versionRuns) in reports)
{
    var averages = versionRuns.Select(r => r.AverageScore).ToList();
    var range = runs > 1 ? $"{averages.Min():0.0}-{averages.Max():0.0}" : "";
    var passRate = versionRuns.Average(r => r.PassRate);
    Console.WriteLine($"{version.Name,-8} {averages.Average(),8:0.0} {range,10} {passRate,10:P0}  {version.Description}");
}

async Task<string> RunPromptAsync(PromptVersion version, IReadOnlyDictionary<string, string> inputs)
{
    var options = new ChatOptions { Instructions = version.Instructions };
    var response = await client.GetResponseAsync(version.Build(inputs), options);
    return response.Text;
}

static void PrintDetails(EvalReport report)
{
    foreach (var result in report.Results)
    {
        Console.WriteLine();
        Console.WriteLine($"Scenario: {result.TestCase.Scenario}");
        Console.WriteLine($"Inputs: {string.Join(", ", result.TestCase.PromptInputs.Select(i => $"{i.Key}={i.Value}"))}");
        Console.WriteLine($"Output:\n{result.Output}");
        Console.WriteLine($"Strengths: {string.Join("; ", result.Grading.Strengths)}");
        Console.WriteLine($"Weaknesses: {string.Join("; ", result.Grading.Weaknesses)}");
        Console.WriteLine($"Reasoning: {result.Grading.Reasoning}");
        Console.WriteLine($"Score: {result.Score}{(result.Passed ? " (pass)" : "")}");
    }
}
