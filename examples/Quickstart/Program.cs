// Yesterday's darts results, event by event. Works on the free key.
//
// Run: DARTS_API_KEY=da_live_... dotnet run --project examples/Quickstart
using DartsApi;

using var darts = new DartsClient();

var last = "";
await foreach (var m in (await darts.Matches.YesterdayAsync()).AllAsync())
{
    if (m.Text("event.name") is { } name && name != last)
    {
        last = name;
        Console.WriteLine($"\n{name}");
    }
    Console.WriteLine($"  {m.Text("winner.name"),-26} {m.Int("winner.score")} - {m.Int("loser.score")}  {m.Text("loser.name")}");
}
if (last == "")
{
    Console.WriteLine("No matches finished yesterday.");
}
