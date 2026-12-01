namespace AiEngineeringCourse.PromptEngineering.Prompts;

// The prompt being engineered: a one-day meal plan for an athlete.
// Each technique from the course becomes a new version below. Old versions stay in the list
// so every run can show whether a change actually moved the score.
internal static class MealPlanPrompts
{
    public static IReadOnlyList<PromptVersion> All { get; } =
    [
        new("v1", "Baseline: the course's deliberately naive first attempt", V1),

        // Next lessons, one version each:
        new("v2", "Being clear and direct", V2),
        // new("v3", "Being specific", V3),
        // new("v4", "Structure with XML tags", V4),
        // new("v5", "Providing examples", V5),
    ];

    private static string V1(IReadOnlyDictionary<string, string> inputs) => $"""
        What should this person eat?

        - Height: {inputs["height"]}
        - Weight: {inputs["weight"]}
        - Goal: {inputs["goal"]}
        - Dietary restrictions: {inputs["restrictions"]}
        """;

    private static string V2(IReadOnlyDictionary<string, string> inputs) => $"""
    Generate a one-day meal plan for an athlete that meets their dietary restrictions

    - Height: {inputs["height"]}
    - Weight: {inputs["weight"]}
    - Goal: {inputs["goal"]}
    - Dietary restrictions: {inputs["restrictions"]}
    """;

}
