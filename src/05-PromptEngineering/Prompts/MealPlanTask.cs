namespace AiEngineeringCourse.PromptEngineering.Prompts;

// What the meal-plan prompt is evaluated on. The Dataset and Evaluation folders stay generic;
// everything specific to meal plans lives here and in MealPlanPrompts.
internal static class MealPlanTask
{
    public const string Description = "Write a compact, concise 1 day meal plan for a single athlete";

    // Checked on every test case, on top of the case's own criteria.
    public const string ExtraCriteria = """
        The output should include:
        - Daily caloric total
        - Macronutrient breakdown
        - Meals with exact foods, portions, and timing
        """;

    // The prompt's placeholders and what each one means; the dataset generator fills them in.
    public static IReadOnlyDictionary<string, string> PromptInputsSpec { get; } = new Dictionary<string, string>
    {
        ["height"] = "Athlete's height in cm",
        ["weight"] = "Athlete's weight in kg",
        ["goal"] = "Goal of the athlete",
        ["restrictions"] = "Dietary restrictions of the athlete",
    };
}
