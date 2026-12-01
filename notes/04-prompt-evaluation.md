# 04 — Prompt evaluation

## What I learned

- An eval is a loop: a dataset of test cases, the prompt under test run on each one, a grade for each
  output, and an average to compare prompt versions by number instead of by eye.
- The model can write the dataset. It's a one-off step (`--GenerateDataset=true`), and the output is
  reviewed and saved to `dataset.json` so every eval runs on the same cases.
- Two kinds of grader complement each other. The model grader judges whether the answer is right.
  Code graders check whether it parses at all: `JsonDocument.Parse` for JSON, constructing a `Regex`
  for patterns, and Roslyn for C#. The final score averages the two.
- Asking the grader for strengths and weaknesses before the score, and putting `Score` last in the
  result record, makes it reason first and commit to a number afterwards.

## What surprised me

- Asking for JSON in the prompt wasn't enough: most runs failed on invalid JSON. The course's trick
  (prefill the assistant turn with a code fence and stop on the closing fence) doesn't carry over,
  because Ollama ignores the prefill and the stop sequence fired whenever the grader quoted fenced
  code. `GetResponseAsync<T>` fixed it: it sends the record's JSON schema as the response format, and
  Ollama can only generate JSON that matches.
- The course checks Python with `ast.parse`. The C# equivalent is a syntax-only Roslyn parse in script
  mode (`SourceCodeKind.Script`), which accepts a bare method without a surrounding class.

## Claude API vs IChatClient differences worth remembering

| Claude API (Python) | IChatClient |
|---|---|
| Prefill ``"```json"`` + ``stop_sequences=["```"]`` | `GetResponseAsync<T>()` with a JSON schema |
| `json.loads(text)` | `response.TryGetResult(out var result)` |
| `ast.parse(code)` | `CSharpSyntaxTree.ParseText(code, options).GetDiagnostics()` |
| `re.compile(pattern)` | `new Regex(pattern, RegexOptions.None, timeout)` |
