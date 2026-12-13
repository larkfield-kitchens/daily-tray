using System.Net;

namespace EventReceiver;

// A simple page: the newest event first, loaded again every five seconds.
public static class EventPage
{
    public static IResult Show(IEnumerable<ReceivedEvent> events)
    {
        var rows = events.Reverse().Take(10).Select(e =>
            $"<tr><td>{e.Time}<td>{Safe(e.Source)}" +
            $"<td>{Safe(e.Name)}<td>{Safe(e.Text)}");

        return Results.Content($$"""
            <!DOCTYPE html>
            <html lang="en">
            <meta charset="utf-8">
            <meta http-equiv="refresh" content="5">
            <title>Events</title>
            <style>
              body { font: 22px/1.5 system-ui, sans-serif; margin: 32px 48px; }
              table { border-collapse: collapse; width: 100%; }
              td, th { border-bottom: 1px solid #cfd6cf; padding: 10px; }
              td, th { text-align: left; vertical-align: top; }
            </style>
            <h1>What happened</h1>
            <table>
              <tr><th>Time<th>From<th>Event<th>Details
              {{string.Join("\n", rows)}}
            </table>
            """, "text/html");
    }

    // Text from outside is shown as text. It never becomes part of the page.
    private static string Safe(string text) => WebUtility.HtmlEncode(text);
}
