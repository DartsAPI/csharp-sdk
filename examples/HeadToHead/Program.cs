// Two players' record against each other. The free key opens the call, and a paid plan reads the whole rivalry.
//
// Run: DARTS_API_KEY=da_live_... dotnet run --project examples/HeadToHead -- "Luke Littler" "Luke Humphries"
using DartsApi;

using var darts = new DartsClient();

var names = args.Length > 1 ? args : ["Luke Littler", "Luke Humphries"];
var ids = new List<string>();
foreach (var name in names.Take(2))
{
    // Of the players with that name, the one with the most matches held.
    var found = (await darts.Players.SearchAsync(name, limit: 20)).Rows.MaxBy(p => p.Int("matches"));
    if (found.Text("player_id") is not { } id)
    {
        Console.WriteLine($"No player found for {name}");
        return;
    }
    ids.Add(id);
}

var rivalry = await darts.Players.HeadToHeadAsync(ids[0], ids[1]);
foreach (var p in rivalry.Row.Rows("players"))
{
    Console.WriteLine($"{p.Text("name"),-26} {p.Int("wins")} wins, {p.Int("legs")} legs");
}
Console.WriteLine();
await foreach (var m in rivalry.AllAsync(max: 10))
{
    Console.WriteLine($"{m.Text("played_on")}  {m.Text("winner.name")} {m.Int("winner.score")} - {m.Int("loser.score")}  {m.Text("event.name")}");
}
