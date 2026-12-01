namespace AiEngineeringCourse.PromptEngineering.Dataset;

// One entry in dataset.json.
// PromptInputs fills the prompt's placeholders (height, weight, ...); SolutionCriteria tells the
// grader what a good answer to this particular case looks like.
internal sealed record TestCase(
    string Scenario,
    Dictionary<string, string> PromptInputs,
    string[] SolutionCriteria);
