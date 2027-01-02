#if NET
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using DodoPayments.Client;
using DodoPayments.Client.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DodoPayments.Client.Tests;

public partial class ReadmeTest
{
    [GeneratedRegex(@"\.(\w+)\.(\w+)\(parameters\)")]
    private static partial Regex CallWithParameters();

    [Fact]
    public void Samples_Compile()
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "README.md"));
        var samples = Enumerable
            .Range(0, lines.Length)
            .Where(line => lines[line] == "```csharp")
            .Select(line => Parse(line + 1, [.. lines.Skip(line + 1).TakeWhile(x => x != "```")]))
            .ToList();
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Select(path => MetadataReference.CreateFromFile(path));

        var errors = CSharpCompilation
            .Create("Readme", samples, references, new(OutputKind.DynamicallyLinkedLibrary))
            .GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
            .ToList();

        Assert.NotEmpty(samples);
        Assert.True(errors.Count == 0, string.Join("\n", errors));
    }

    /// <summary>
    /// Puts a sample in a method of its own class. The sample can use the fields of that class without
    /// a declaration. An error has the line number of the README.
    /// </summary>
    static SyntaxTree Parse(int linesBefore, List<string> sample)
    {
        var call = CallWithParameters().Match(string.Join("\n", sample));
        var parameters = call.Success
            ? typeof(DodoPaymentsClient)
                .GetProperty(call.Groups[1].Value)!
                .PropertyType.GetMethods()
                .Where(method => method.Name == call.Groups[2].Value)
                .Select(method => method.GetParameters()[0].ParameterType)
                .Single(typeof(ParamsBase).IsAssignableFrom)
            : typeof(object);
        var start =
            sample.FindLastIndex(line => line.StartsWith("using ") && !line.Contains('=')) + 1;
        sample[start] =
            $"class ReadmeLine{linesBefore + 1} {{ {typeof(DodoPaymentsClient)} client = null!; "
            + $"{parameters} parameters = null!; string path = null!; "
            + "Microsoft.AspNetCore.Builder.WebApplication app = null!; "
            + $"async System.Threading.Tasks.Task Sample() {{ {sample[start]}";

        return CSharpSyntaxTree.ParseText(
            new string('\n', linesBefore) + string.Join("\n", sample) + "\n}}",
            new CSharpParseOptions(LanguageVersion.CSharp12),
            "README.md"
        );
    }
}
#endif
