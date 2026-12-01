using AiEngineeringCourse.PromptEngineering.Dataset;

namespace AiEngineeringCourse.PromptEngineering.Evaluation;

// One graded test case.
internal sealed record EvalResult(TestCase TestCase, string Output, GradingResult Grading)
{
    // A case passes when the grader gives it at least this score.
    public const int PassingScore = 7;

    public int Score => Grading.Score;

    public bool Passed => Score >= PassingScore;
}
