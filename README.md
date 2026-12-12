# ai-engineering-course

[![build](https://github.com/rPartu/ai-engineering-course/actions/workflows/build.yml/badge.svg)](https://github.com/rPartu/ai-engineering-course/actions/workflows/build.yml)

Exercises from my AI engineering learning path, written in C# with
[Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai) (`IChatClient`)
against a local Ollama model.

The first course is Anthropic Academy's
[*Building with the Claude API*](https://anthropic.skilljar.com/claude-with-the-anthropic-api). Its notebooks are Python and call
the paid API, so I read them and rewrite each exercise here.

## Layout

| Path | What |
|---|---|
| `src/Infrastructure` | `AI/ChatClientHostingExtensions`: the one place the `IChatClient` is registered; shared `appsettings.json` |
| `src/01-Messages` | Messages, multi-turn, structured outputs |
| `src/02-ToolUse` | Reminder assistant: tool functions and schemas, the tool loop by hand vs `UseFunctionInvocation()`, compared on tool calls, tokens and time, with a switch to simulate a failing tool |
| `src/03-Streaming` | `GetStreamingResponseAsync()`, Ollama prompt-reuse timing |
| `src/04-PromptEvaluation` | Test datasets, running a prompt over them, model- and code-based grading |
| `src/05-PromptEngineering` | Improving a prompt one technique at a time and scoring each version |
| `src/06-Caching` | Time to first token with a long system prompt, cold vs. cached, on Ollama |
| `notes/` | One short note per module: what I learned, what surprised me |

Each module is a standalone snapshot of that point in the course, so lesson code (datasets, graders)
is copied forward rather than shared. Only what every module needs, the `IChatClient` setup, lives in
`src/Infrastructure`.

## Setup

Needs the .NET 10 SDK (or later) and [Ollama](https://ollama.com).

```bash
ollama pull qwen3.5:4b
dotnet run --project src/01-Messages
```

## Configuration

Settings live in [`src/Infrastructure/appsettings.json`](src/Infrastructure/appsettings.json) and are copied
next to every module. Override them without editing the file:

| Setting | Default | Environment variable | Command line |
|---|---|---|---|
| `Ollama:Endpoint` | `http://localhost:11434` | `Ollama__Endpoint` | `--Ollama:Endpoint=...` |
| `Ollama:Model` | `qwen3.5:4b` | `Ollama__Model` | `--Ollama:Model=...` |

For example: `dotnet run --project src/01-Messages -- --Ollama:Model=llama3.2`.

Thinking is off by default (`ReasoningEffort.None` in `ChatClientHostingExtensions`): qwen3.5 can spend
Ollama's whole token budget reasoning and return an empty answer. A request can turn it back on by
setting `ChatOptions.Reasoning`.

## Running the prompt evaluation

Module 4 runs a prompt over the test cases in
[`src/04-PromptEvaluation/dataset.json`](src/04-PromptEvaluation/dataset.json) and scores each answer:

```bash
dotnet run --project src/04-PromptEvaluation
```

To have the model write a fresh set of test cases, run it with `--GenerateDataset=true`. It prints a JSON
array to review and paste into `dataset.json`; the eval itself never overwrites the file.

```bash
dotnet run --project src/04-PromptEvaluation -- --GenerateDataset=true
```

## Running the prompt engineering evals

Module 5 improves a meal-plan prompt one technique at a time. Each version lives in
[`MealPlanPrompts.cs`](src/05-PromptEngineering/Prompts/MealPlanPrompts.cs), and the evaluator scores
them on the same dataset so you can see whether a change helped:

```bash
dotnet run --project src/05-PromptEngineering                  # every version, side by side
dotnet run --project src/05-PromptEngineering -- --Prompt=v1   # one version, with outputs and grader notes
dotnet run --project src/05-PromptEngineering -- --Runs=3      # repeat each version and show the score range
```

The outputs differ from run to run, so a single run can be misleading. Before deciding a new version
is better, use `--Runs=3`: if two versions' score ranges overlap, the difference isn't real yet.

`--GenerateDataset=true` prints a fresh dataset to paste into
[`dataset.json`](src/05-PromptEngineering/dataset.json).

## Measuring prompt caching

Module 6 sends the same long system prompt four times (cold, cached, prefix changed, cached again) and
prints the time to first token for each. On Ollama the column to watch is `Prompt ms`; Ollama caches the
prefix on its own while the model stays loaded.

```bash
dotnet run --project src/06-Caching               # one pass
dotnet run --project src/06-Caching -- --Runs=5   # five passes, median per request
```

> [!NOTE]
> To make the first request cold, the module unloads the configured Ollama model at the start of each
> pass. Anything else using that model will have to wait for it to load again.

## License

[MIT](LICENSE). The exercises are my own rewrites; the course material itself belongs to its authors.
