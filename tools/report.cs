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

// A line counts as covered when at least one test ran it.
var code = Directory.GetFiles(folder, "coverage.xml", SearchOption.AllDirectories)
    .SelectMany(file => XDocument.Load(file).Descendants("class"))
    .SelectMany(type => type.Descendants("line").Select(line => new
    {
        File = Path.GetFileName(type.Attribute("filename")!.Value),
        Number = line.Attribute("number")!.Value,
        Covered = line.Attribute("hits")!.Value != "0",
    }))
    .Where(line => line.File.EndsWith(".cs"))
    .GroupBy(line => (line.File, line.Number))
    .Select(same => (same.Key.File, Covered: same.Any(line => line.Covered)))
    .ToList();

lines.Add("## Code coverage");
lines.Add($"All code: {Percent(code)} %");
lines.Add("");
lines.Add("| File | Covered |");
lines.Add("|---|---|");

foreach (var file in code.GroupBy(line => line.File).OrderBy(file => Percent(file)))
{
    lines.Add($"| {file.Key} | {Percent(file)} % |");
}

File.WriteAllLines("report.md", lines);
Console.WriteLine(string.Join("\n", lines));

static int Percent(IEnumerable<(string File, bool Covered)> lines) =>
    lines.Any() ? 100 * lines.Count(line => line.Covered) / lines.Count() : 0;
