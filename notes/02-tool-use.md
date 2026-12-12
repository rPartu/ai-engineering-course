# 02 — Tool use

## What I learned

- A tool is a C# method plus a JSON schema. `AIFunctionFactory.Create` builds the schema from the
  parameters and their `[Description]` attributes, so the descriptions are the tool's documentation for the model.
- The tool loop is: call the model, run every `FunctionCallContent` it returns, send the results back as
  `FunctionResultContent` in one `Tool` message (matched by `CallId`), and repeat until it answers without
  asking for a tool. Cap the rounds: a small model can keep asking.
- `UseFunctionInvocation()` runs the same loop in one `GetResponseAsync` call. The tool calls and results
  are still there, in `response.Messages`, and `response.Usage` adds up the tokens of every model call.
  In my own loop each response only reports its own tokens, so I have to add them up myself.
- `ChatResponse.Text` joins the text of every assistant message in the response, not only the last one.

## What surprised me

- **Argument types matter more than I expected.** The model sent the duration as `P177D` (an ISO 8601
  duration), which System.Text.Json can't read into a `TimeSpan`. The tool failed twice, and the model then
  worked out the date itself and got it wrong (29 April instead of 27 June). Plain `int days, hours, minutes`
  parameters fixed it.
- **`UseFunctionInvocation()` hides tool errors by default.** The model only gets `Error: Function failed.`
  With `IncludeDetailedErrors = true` it gets `Error: Function failed. Exception: Reminder service unavailable.`
  and tells the user the reminder failed. My own loop sends `Error: <message>`.
- **The model's answer is not proof the action happened.** With `set_reminder` failing on every call, the
  model said the reminder was set: once after a generic error, once after "retrying", and once without
  calling `set_reminder` at all. Only the tool results show what really happened, so checks and evals should
  read those, not the final answer.
- The first run of the program is slower because Ollama loads the model, so compare times on later runs.
