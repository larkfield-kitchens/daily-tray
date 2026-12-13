using System.Collections.Concurrent;
using EventReceiver;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Warning);

var app = builder.Build();
var secret = app.Configuration["Webhook:Secret"];
var events = new ConcurrentQueue<ReceivedEvent>();

// GitHub and Azure DevOps call this address each time something happens.
app.MapPost("/events", async (HttpRequest request) =>
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();

    if (!Signature.IsValid(request, body, secret))
    {
        return Results.Unauthorized();
    }

    var received = ReceivedEvent.Read(request, body);
    events.Enqueue(received);
    Console.WriteLine($"{received.Time}  {received.Source}  {received.Name}");
    return Results.Accepted();
});

// People open this address to see what arrived.
app.MapGet("/", () => EventPage.Show(events));

app.Run();
