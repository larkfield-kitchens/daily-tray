using System.Text.Json;

namespace EventReceiver;

// The four things we keep from each event.
public record ReceivedEvent(string Time, string Source, string Name, string Text)
{
    public static ReceivedEvent Read(HttpRequest request, string body)
    {
        var time = DateTime.Now.ToString("HH:mm:ss");
        var data = JsonDocument.Parse(body).RootElement;
        var gitHubName = request.Headers["X-GitHub-Event"].ToString();

        if (gitHubName != "")
        {
            var action = Find(data, "action");
            var subject = Find(data, "pull_request", "title")
                + Find(data, "issue", "title")
                + Find(data, "ref");
            return new(time, "GitHub", gitHubName, $"{action} {subject}".Trim());
        }

        // For a card we keep its title and its new state. Other events bring their own sentence.
        var name = Find(data, "eventType");
        var title = Find(data, "resource", "revision", "fields", "System.Title");
        var state = Find(data, "resource", "revision", "fields", "System.State");
        var text = title == "" ? Find(data, "message", "text") : $"{title}: {state}";
        return new(time, "Azure DevOps", name, text);
    }

    // Follows a path like message > text. Answers "" when a part is missing.
    private static string Find(JsonElement data, params string[] path)
    {
        foreach (var part in path)
        {
            if (data.ValueKind != JsonValueKind.Object ||
                !data.TryGetProperty(part, out data))
            {
                return "";
            }
        }

        return data.ToString();
    }
}
