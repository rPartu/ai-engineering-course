using System.Text.Json;
using System.Text.RegularExpressions;

using AiEngineeringCourse.PromptEvaluation.Dataset;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace AiEngineeringCourse.PromptEvaluation.Grading;

// Code-based graders: check that the answer is valid syntax for the format the test case asks for.
// They don't check that the answer is right (the model grader does that), only that it parses:
// 10 if it does, 0 if it doesn't.
internal static partial class CodeGraders
{
    private const int Pass = 10;
    private const int Fail = 0;

    public static int Grade(string output, SolutionFormat format)
    {
        var code = ExtractCode(output);

        return format switch
        {
            SolutionFormat.Json => GradeJson(code),
            SolutionFormat.Regex => GradeRegex(code),
            SolutionFormat.CSharp => GradeCSharp(code),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unknown solution format."),
        };
    }

    public static int GradeJson(string code)
    {
        try
        {
            using var document = JsonDocument.Parse(code);
            return Pass;
        }
        catch (JsonException)
        {
            return Fail;
        }
    }

    // Validated with .NET's regex syntax, the flavour a C# answer would use.
    public static int GradeRegex(string code)
    {
        try
        {
            _ = new Regex(code, RegexOptions.None, TimeSpan.FromSeconds(1));
            return Pass;
        }
        catch (ArgumentException)
        {
            return Fail;
        }
    }

    // Roslyn's parser checks the syntax without compiling or running the code, like Python's
    // ast.parse in the course. Script mode lets a standalone method parse without a class around it.
    public static int GradeCSharp(string code)
    {
        var options = CSharpParseOptions.Default.WithKind(SourceCodeKind.Script);
        var tree = CSharpSyntaxTree.ParseText(code, options);

        return tree.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error) ? Fail : Pass;
    }

    // Models usually wrap code in a Markdown fence (```csharp ... ```) and sometimes wrap a regex
    // in single backticks. Grade what's inside; otherwise the fence alone would fail every parser.
    public static string ExtractCode(string output)
    {
        var fenced = FencedBlock().Match(output);
        var code = fenced.Success ? fenced.Groups["code"].Value : output;

        return code.Trim().Trim('`');
    }

    [GeneratedRegex(@"```[\w+-]*[ \t]*\r?\n(?<code>.*?)```", RegexOptions.Singleline)]
    private static partial Regex FencedBlock();
}
