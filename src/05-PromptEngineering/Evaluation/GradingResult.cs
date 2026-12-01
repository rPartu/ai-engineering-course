namespace AiEngineeringCourse.PromptEngineering.Evaluation;

// Score comes last so the model writes its reasoning before it commits to a number.
internal sealed record GradingResult(string[] Strengths, string[] Weaknesses, string Reasoning, int Score);
