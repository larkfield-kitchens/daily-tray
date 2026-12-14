// The quality gate. It stops the pipeline when a rule is not met.
// Use: dotnet run tools/gate.cs report.md 80

using System.Text.RegularExpressions;

var report = File.Exists(args[0]) ? File.ReadAllText(args[0]) : "";
var wanted = int.Parse(args[1]);

var tests = Regex.Match(report, @"(\d+) of (\d+) tests passed");
var coverage = Regex.Match(report, @"All code: (\d+) %");

// No number means no proof, so a missing number also stops the change.
var testsPass = tests.Success
    && tests.Groups[1].Value == tests.Groups[2].Value
    && tests.Groups[2].Value != "0";

var enoughCoverage = coverage.Success
    && int.Parse(coverage.Groups[1].Value) >= wanted;

Show(testsPass, "Every test passes", tests);
Show(enoughCoverage, $"Tests touch at least {wanted} % of the code", coverage);

var open = testsPass && enoughCoverage;
Console.WriteLine(open ? "The gate is open." : "The gate is closed.");
return open ? 0 : 1;

static void Show(bool passed, string rule, Match found)
{
    var mark = passed ? "PASS" : "STOP";
    var proof = found.Success ? found.Value : "no data";
    Console.WriteLine($"{mark}  {rule} ({proof})");
}
