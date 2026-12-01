# 05 — Prompt engineering

## What I learned

- Prompt engineering is iteration: write a prompt, evaluate it, apply one technique, evaluate again,
  and keep a change only if the score moves.
- Each technique becomes a new version in `MealPlanPrompts`. Old versions stay in the list, so every
  run compares them all on the same dataset.
- Mandatory criteria (`ExtraCriteria`) apply to every test case on top of each case's own criteria.
  The grader is told to cap the score at 3 when one is missing.

## Results

Three runs per version (`--Runs=3`) with qwen3.5:4b, 3 test cases.

| Version | Technique | Average | Range | Pass rate |
|---|---|---|---|---|
| v1 | Baseline: "What should this person eat?" | 4.8 | 4.0–5.3 | 22% |
| v2 | Being clear and direct | | | |
| v3 | Being specific | | | |
| v4 | Structure with XML tags | | | |
| v5 | Providing examples | | | |

## What surprised me

- One run isn't enough to compare prompts. With the same prompt and dataset, v1 scored 4.0 in one
  run and 6.3 in the next. Setting the grader to `Temperature = 0` removed most of the judge's noise;
  `--Runs=N` shows how much the prompt's own outputs still vary. If two versions' ranges overlap, the
  difference isn't real yet.
- A small model is a lenient grader. It gave 4 to outputs that missed a mandatory requirement, even
  though the prompt says to cap those at 3.
- Generated datasets need a review. The 4B model wrote a height of `",0 cm"`, left restrictions
  empty, and in another run wrapped every value in braces (`"{175}"`).
