using System.Text.Json.Serialization;

namespace AiEngineeringCourse.PromptEvaluation.Dataset;

// The answer type a test case expects; the code graders check the output parses as it.
// Written in lowercase in dataset.json, and the generator's schema only allows these values.
[JsonConverter(typeof(JsonStringEnumConverter<SolutionFormat>))]
internal enum SolutionFormat
{
    [JsonStringEnumMemberName("csharp")]
    CSharp,

    [JsonStringEnumMemberName("json")]
    Json,

    [JsonStringEnumMemberName("regex")]
    Regex,
}
