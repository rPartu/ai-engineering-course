using System.Diagnostics;

using AiEngineeringCourse.Infrastructure.AI;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using OllamaSharp;
using OllamaSharp.Models;
using OllamaSharp.Models.Chat;

using OllamaChatRole = OllamaSharp.Models.Chat.ChatRole;

// Module 6: prompt caching.
// Time to first token (TTFT) with a long system prompt, cold vs. repeated, on Ollama.
//
// Ollama caches without being asked: it keeps the KV cache of the last request while the model stays
// loaded, and a new request that starts with the same text only processes the tokens after the match.
// (Claude's prompt caching is the same idea, but you mark what to cache with cache_control.)
//
// Four requests:
//   1. cold          - the model is unloaded first, so loading and the whole prompt are paid for
//   2. warm          - same system prompt, different question: the prefix should come from the cache
//   3. prefix change - the very start of the system prompt changes, so nothing matches
//   4. warm again    - same as 3's system prompt: cached again
//
//   dotnet run --project src/06-Caching                 one pass
//   dotnet run --project src/06-Caching -- --Runs=5     five passes; the table shows the median

// Above Ollama's default context window on purpose: a prompt longer than the window is cut from the
// front, which changes the prefix on every request and defeats the cache.
const int ContextWindowTokens = 16384;

// Only the time to the first token matters here, so the answers are kept short.
const int MaxOutputTokens = 30;

// 400 items of reference data make a system prompt of about 5,000 tokens: long enough that
// processing it is most of the time to first token.
const int ReferenceItemCount = 400;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});
builder.AddOllamaChatClient();

using var host = builder.Build();
var chatClient = host.Services.GetRequiredService<IChatClient>();

// IChatClient has no keep_alive, context window or Ollama timings, so drop down to the
// OllamaSharp client underneath it. GetService looks through the pipeline Infrastructure built.
var ollama = chatClient.GetService<OllamaApiClient>()
    ?? throw new InvalidOperationException("The registered IChatClient is not backed by OllamaSharp.");
var model = ollama.SelectedModel;

// Timings vary from run to run, so repeat the whole sequence and report the median.
var passes = Math.Max(1, builder.Configuration.GetValue("Runs", 1));

// The version goes first, so a new version changes the very first tokens and nothing after
// it can match: that is how request 3 is made cold.
var referenceData = string.Join(" ", Enumerable.Range(1, ReferenceItemCount).Select(i => $"Item {i} has value {i * 7}."));
string SystemPrompt(int version) =>
    $"Prompt version {version}. You are a precise assistant. Answer in one short sentence. Reference data: {referenceData}";

(string Label, int Version, string Question)[] requests =
[
    ("1 cold", 1, "What is the value of item 42?"),
    ("2 warm", 1, "What is the value of item 99?"),
    ("3 prefix change", 2, "What is the value of item 42?"),
    ("4 warm again", 2, "What is the value of item 7?"),
];

var samples = requests.Select(_ => new List<Timing>()).ToArray();
for (var pass = 1; pass <= passes; pass++)
{
    Console.WriteLine($"Pass {pass}/{passes}...");

    // Unload the model so request 1 pays for loading it too, like the first request after a restart.
    // Unloading also drops the cache, so request 1 is cold on every pass.
    await ollama.RequestModelUnloadAsync(model);

    for (var i = 0; i < requests.Length; i++)
    {
        samples[i].Add(await TimeRequestAsync(SystemPrompt(requests[i].Version), requests[i].Question));
    }
}

Console.WriteLine();
Console.WriteLine($"Ollama ({model}), median of {passes} pass{(passes == 1 ? "" : "es")}");
Console.WriteLine($"{"Request",-16} {"TTFT ms",8} {"TTFT range",12} {"Load ms",8} {"Prompt ms",10} {"Prompt tokens",14}");
for (var i = 0; i < requests.Length; i++)
{
    var timings = samples[i];
    var ttfts = timings.Select(t => t.TimeToFirstToken).ToList();
    var range = passes > 1 ? $"{ttfts.Min().TotalMilliseconds:F0}-{ttfts.Max().TotalMilliseconds:F0}" : "";
    Console.WriteLine(
        $"{requests[i].Label,-16} {Median(ttfts).TotalMilliseconds,8:F0} {range,12} " +
        $"{Median(timings.Select(t => t.Load)).TotalMilliseconds,8:F0} " +
        $"{Median(timings.Select(t => t.PromptEval)).TotalMilliseconds,10:F0} " +
        $"{timings[^1].PromptTokens,14}");
}
Console.WriteLine();
Console.WriteLine("Prompt ms is the cache at work: it drops when the prefix comes from the cache. Prompt tokens");
Console.WriteLine("stays the same because Ollama counts the cached tokens in prompt_eval_count too.");

// One Ollama request, streamed. TTFT is measured here, on the client, to the first chunk with text;
// the other timings come from the last chunk, where Ollama reports its own durations.
async Task<Timing> TimeRequestAsync(string system, string question)
{
    var request = new ChatRequest
    {
        Model = model,
        Messages = [new Message(OllamaChatRole.System, system), new Message(OllamaChatRole.User, question)],
        Stream = true,
        Think = false,
        KeepAlive = "10m",
        Options = new RequestOptions { NumCtx = ContextWindowTokens, NumPredict = MaxOutputTokens },
    };

    var start = Stopwatch.GetTimestamp();
    TimeSpan? timeToFirstToken = null;
    ChatDoneResponseStream? done = null;
    await foreach (var chunk in ollama.ChatAsync(request))
    {
        if (timeToFirstToken is null && !string.IsNullOrEmpty(chunk?.Message?.Content))
        {
            timeToFirstToken = Stopwatch.GetElapsedTime(start);
        }

        if (chunk is ChatDoneResponseStream last)
        {
            done = last;
        }
    }

    return new Timing(
        TimeToFirstToken: timeToFirstToken ?? Stopwatch.GetElapsedTime(start),
        Load: FromNanoseconds(done?.LoadDuration ?? 0),
        PromptEval: FromNanoseconds(done?.PromptEvalDuration ?? 0),
        PromptTokens: done?.PromptEvalCount ?? 0);
}

// Ollama reports durations in nanoseconds; a TimeSpan tick is 100 nanoseconds.
static TimeSpan FromNanoseconds(long nanoseconds) => TimeSpan.FromTicks(nanoseconds / TimeSpan.NanosecondsPerTick);

static TimeSpan Median(IEnumerable<TimeSpan> values)
{
    var sorted = values.Order().ToList();
    var middle = sorted.Count / 2;
    return sorted.Count % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
}

internal sealed record Timing(TimeSpan TimeToFirstToken, TimeSpan Load, TimeSpan PromptEval, long PromptTokens);
