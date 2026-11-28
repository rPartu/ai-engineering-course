# ai-engineering-course

Exercises from my AI engineering learning path, written in C# with
[Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai) (`IChatClient`)
against a local Ollama model.

The first course is Anthropic Academy's *Building with the Claude API*. Its notebooks are Python and call
the paid API, so I read them and rewrite each exercise here.

## Layout

| Path | What |
|---|---|
| `src/Infrastructure` | `AI/ChatClientFactory`: the one place the `IChatClient` is built |
| `src/01-Messages` | Messages, multi-turn, structured outputs |
| `src/02-ToolUse` | Tool loop by hand, then `UseFunctionInvocation()` *(to add)* |
| `src/03-Streaming` | `GetStreamingResponseAsync()`, Ollama prompt-reuse timing *(to add)* |
| `notes/` | One short note per module: what I learned, what surprised me |

## Setup

Needs the .NET 10 SDK and [Ollama](https://ollama.com).

```bash
ollama pull llama3.2
dotnet add src/Infrastructure package Microsoft.Extensions.AI
dotnet add src/Infrastructure package OllamaSharp
dotnet run --project src/01-Messages
```

`OLLAMA_ENDPOINT` and `OLLAMA_MODEL` override the defaults (`http://localhost:11434`, `llama3.2`).
