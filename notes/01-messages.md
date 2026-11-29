# 01 — Messages and structured outputs

## What I learned

- The API is stateless: every call sends the whole conversation. Multi-turn chat is just a
  `List<ChatMessage>` that I append the user turn and the assistant's answer to before the next call.
- The system prompt is not a message in the history. With `IChatClient` it goes in
  `ChatOptions.Instructions`, so the history only holds user and assistant turns.
- `Temperature` lives on `ChatOptions` too, next to the instructions, so one options object
  describes how every call in the conversation should behave.

## What surprised me

- Thinking models can return an empty answer. qwen3.5 spent Ollama's token budget on reasoning and
  stopped with `FinishReason.Length` before writing anything. Thinking is now off by default in
  `Infrastructure` (`ReasoningEffort.None`), and a request can turn it back on.
- Only the answer text should go back into the history. Sending the reasoning back fills the
  context window within a couple of turns.

## Claude API vs IChatClient differences worth remembering

| Claude API (Python) | IChatClient |
|---|---|
| `system=` parameter on `messages.create` | `ChatOptions.Instructions` |
| `messages=[{"role": ..., "content": ...}]` | `List<ChatMessage>` with `ChatRole.User` / `ChatRole.Assistant` |
| `response.content[0].text` | `response.Text` |
| `stop_reason` | `response.FinishReason` |
| `stop_sequences=` | `ChatOptions.StopSequences` |
