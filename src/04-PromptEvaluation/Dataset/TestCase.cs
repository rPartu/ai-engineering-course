namespace AiEngineeringCourse.PromptEvaluation.Dataset;

// One entry in dataset.json: the task to solve and the answer type it expects.
internal sealed record TestCase(string Task, SolutionFormat Format);
