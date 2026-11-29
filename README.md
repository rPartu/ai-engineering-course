# ai-engineering-course

Exercises from my AI engineering learning path, written in C# with
[Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai) (`IChatClient`)
against a local Ollama model.

The first course is Anthropic Academy's *Building with the Claude API*. Its notebooks are Python and call
the paid API, so I read them and rewrite each exercise here.

## Layout

| Path | What |
|---|---|
| `src/Infrastructure` | `AI/ChatClientHostingExtensions`: the one place the `IChatClient` is registered; shared `appsettings.json` |
| `src/01-Messages` | Messages, multi-turn, structured outputs |
| `src/02-ToolUse` | Tool loop by hand, then `UseFunctionInvocation()` *(to add)* |
| `src/03-Streaming` | `GetStreamingResponseAsync()`, Ollama prompt-reuse timing |
| `notes/` | One short note per module: what I learned, what surprised me |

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

## License

[MIT](LICENSE). The exercises are my own rewrites; the course material itself belongs to its authors.
