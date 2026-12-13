// Reads the results of all tests and writes a short report.
// Use: dotnet run tools/report.cs results

using System.Xml.Linq;

var folder = args.Length > 0 ? args[0] : "results";

var tests = Directory.GetFiles(folder, "*.trx", SearchOption.AllDirectories)
    .SelectMany(file => XDocument.Load(file).Descendants())
    .Where(element => element.Name.LocalName == "UnitTestResult")
    .Select(test => new
    {
        Name = test.Attribute("testName")!.Value,
        Passed = test.Attribute("outcome")!.Value == "Passed",
    })
    .ToList();

var lines = new List<string>
{
    "## Tests",
    $"{tests.Count(test => test.Passed)} of {tests.Count} tests passed.",
};

lines.AddRange(tests
    .Where(test => !test.Passed)
    .Select(test => $"- Failed: {test.Name}"));

File.WriteAllLines("report.md", lines);
Console.WriteLine(string.Join("\n", lines));
