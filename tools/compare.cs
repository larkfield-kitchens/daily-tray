// Asks a site many times, and compares the versions that answer.
// It ends with an error when the newest version fails more than the others.
// Use: dotnet run tools/compare.cs https://my-site 200

using System.Diagnostics;

var address = args[0];
var times = args.Length > 1 ? int.Parse(args[1]) : 200;
var answers = new List<(string Version, bool Failed, double Milliseconds)>();

for (var i = 0; i < times; i++)
{
    // A new client each time, so that every question can reach another version.
    using var client = new HttpClient();
    var watch = Stopwatch.StartNew();
    using var answer = await client.GetAsync($"{address}/?school={i % 240 + 1}");

    var version = answer.Headers.TryGetValues("X-Version", out var found)
        ? found.First()
        : "unknown";
    answers.Add((version, !answer.IsSuccessStatusCode, watch.ElapsedMilliseconds));
}

var versions = answers.GroupBy(answer => answer.Version).OrderBy(group => group.Key);
Console.WriteLine("Version     Asked  Failed  95 of 100 within");

foreach (var version in versions)
{
    var sorted = version.Select(answer => answer.Milliseconds).Order().ToList();
    var p95 = sorted[(int)(sorted.Count * 0.95)];
    var failed = version.Count(answer => answer.Failed);
    Console.WriteLine($"{version.Key,-10} {sorted.Count,6} {failed,7} {p95,11} ms");
}

double Share(IEnumerable<(string, bool Failed, double)> group) =>
    group.Average(answer => answer.Failed ? 1.0 : 0.0);

var newest = versions.Last();
var others = versions.SkipLast(1).SelectMany(group => group).ToList();
var worse = Share(newest) > (others.Count > 0 ? Share(others) : 0) + 0.01;

Console.WriteLine(worse ? $"STOP: {newest.Key} fails more often." : "Go on.");
return worse ? 1 : 0;
