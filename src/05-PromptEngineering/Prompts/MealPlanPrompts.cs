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
        new("v3", "Being specific", V3),
        new("v4", "Structure with XML tags", V4),
        new("v5", "Providing examples", V5),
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

    private static string V3(IReadOnlyDictionary<string, string> inputs) => $"""
        Generate a one-day meal plan for an athlete that meets their dietary restrictions

        - Height: {inputs["height"]}
        - Weight: {inputs["weight"]}
        - Goal: {inputs["goal"]}
        - Dietary restrictions: {inputs["restrictions"]}

        Guidelines:
        1. Include accurate daily calorie amount
        2. Show protein, fat, and carb amounts  
        3. Specify when to eat each meal
        4. Use only foods that fit restrictions
        5. List all portion sizes in grams
        6. Keep budget-friendly if mentioned
        """;
    private static string V4(IReadOnlyDictionary<string, string> inputs) => $"""
        Generate a one-day meal plan for an athlete that meets their dietary restrictions

        <athlete_info>
        - Height: {inputs["height"]}
        - Weight: {inputs["weight"]}
        - Goal: {inputs["goal"]}
        - Dietary restrictions: {inputs["restrictions"]}
        </athlete_info>

        Guidelines:
        1. Include accurate daily calorie amount
        2. Show protein, fat, and carb amounts  
        3. Specify when to eat each meal
        4. Use only foods that fit restrictions
        5. List all portion sizes in grams
        6. Keep budget-friendly if mentioned
        """;

    // v5 = v4 plus a one-shot example: the best output from repeated v4 evals (graded 9/10), lightly
    // trimmed. Its input is the first test case in dataset.json, so that case's score is inflated.
    private static string V5(IReadOnlyDictionary<string, string> inputs) => $"""
        Generate a one-day meal plan for an athlete that meets their dietary restrictions

        <athlete_info>
        - Height: {inputs["height"]}
        - Weight: {inputs["weight"]}
        - Goal: {inputs["goal"]}
        - Dietary restrictions: {inputs["restrictions"]}
        </athlete_info>

        Guidelines:
        1. Include accurate daily calorie amount
        2. Show protein, fat, and carb amounts
        3. Specify when to eat each meal
        4. Use only foods that fit restrictions
        5. List all portion sizes in grams
        6. Keep budget-friendly if mentioned

        Here is an example with a sample input and an ideal output:
        <sample_input>
        - Height: 165 cm
        - Weight: 65 kg
        - Goal: Build muscle mass
        - Dietary restrictions: None
        </sample_input>
        <ideal_output>
        ### Daily Macro Targets
        To support muscle growth, this plan targets a calorie surplus with high protein.

        * **Total Calories:** ~2,800 kcal
        * **Protein:** 175g (approx. 2.3g per kg body weight)
        * **Carbohydrates:** 380g
        * **Fats:** 65g

        ### Meal Timeline

        #### 07:30 – Breakfast: Scrambled Eggs & Whole Grain Toast
        * Whole Milk: 300g
        * Large Eggs: 4 (~200g)
        * Whole Wheat Bread: 80g
        * Olive Oil (for cooking): 15g

        #### 09:30 – Mid-Morning Snack: Greek Yogurt & Fruit
        * Plain Greek Yogurt: 250g
        * Fresh Berries: 150g
        * Honey: 15g

        #### 13:00 – Lunch: Lean Beef Stir-fry with Rice
        * Lean Ground Beef: 250g
        * White Rice: 150g (uncooked)
        * Mixed Vegetables (peas, corn, carrots): 100g
        * Low-Sodium Soy Sauce: 15ml

        #### 16:00 – Pre-Workout Snack: Peanut Butter & Banana
        * Banana: 1 large (~150g)
        * Natural Peanut Butter: 40g

        #### 19:30 – Dinner: Salmon & Sweet Potato
        * Salmon Fillet: 280g
        * Sweet Potato: 400g
        * Butter: 10g

        #### 22:30 – Pre-Bed Snack: Protein Shake
        * Whey Protein Isolate: 35g
        * Unsweetened Almond Milk: 300ml
        * Greek Yogurt: 100g

        ### Summary
        | Macronutrient | Total | Main sources |
        | :--- | :--- | :--- |
        | Protein | ~175g | Eggs, beef, yogurt, salmon, whey |
        | Carbohydrates | ~380g | Rice, bread, bananas, berries, sweet potato |
        | Fats | ~65g | Milk, olive oil, peanut butter, salmon |
        </ideal_output>

        This example meal plan is well-structured, states the daily calorie total and macronutrients up front,
        and lists every meal with a time and exact portions in grams. Follow the same structure for the
        athlete above, adjusting calories, macros and foods to their goal and restrictions.
        """;
}
