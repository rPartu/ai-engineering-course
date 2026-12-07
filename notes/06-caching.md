# 06 — Prompt caching

## What I learned

- Caching a prompt means reusing the work done on its first tokens (the KV cache) instead of
  processing them again. It only works for a prefix: the cached part has to match from the very
  first token.
- Ollama does it on its own. It keeps the KV cache of the last request while the model stays loaded
  (`keep_alive`), and a new request that starts with the same text only processes what comes after.
  Claude does the same thing, but you mark what to cache with `cache_control`.
- So what goes first matters: put what never changes (instructions, reference data) at the start of
  the prompt and what changes (the question) at the end. One changed word at the start makes the
  whole prompt cold again.
- Time to first token on a cold start is mostly loading the model, not the prompt. Unloading the
  model also drops its cache.
- The context window has to fit the whole prompt. If it doesn't, Ollama cuts the prompt from the
  front, the prefix is different on every request and nothing is cached.
- `IChatClient` doesn't expose any of this (`keep_alive`, context window, Ollama's own timings), but
  `GetService<OllamaApiClient>()` gives the client underneath without building a second one.

## Results

qwen3.5:4b, system prompt of about 5,000 tokens, median of 3 passes (`--Runs=3`):

| Request         | TTFT ms | TTFT range | Load ms | Prompt ms |
|-----------------|--------:|-----------:|--------:|----------:|
| 1 cold          |    2309 |  2299-2342 |    1859 |       445 |
| 2 warm          |     116 |    115-117 |       3 |       108 |
| 3 prefix change |     420 |    418-421 |       3 |       382 |
| 4 warm again    |     117 |    116-117 |       3 |       109 |

## What surprised me

- `prompt_eval_count` doesn't drop when the prefix is cached: Ollama still reports the whole prompt
  (about 4,980 tokens on every request). The only sign of the cache is `prompt_eval_duration`.
- How big the difference is even on a small local model: between 3 and 4 times faster to the first token
  once the prefix is cached, and about 20x against a cold start.
