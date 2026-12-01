namespace AiEngineeringCourse.PromptEngineering.Evaluation;

// The results of one evaluation run: one prompt version over the whole dataset.
internal sealed record EvalReport(IReadOnlyList<EvalResult> Results)
{
    public double AverageScore => Results.Count == 0 ? 0 : Results.Average(r => r.Score);

    public double PassRate => Results.Count == 0 ? 0 : (double)Results.Count(r => r.Passed) / Results.Count;
}
