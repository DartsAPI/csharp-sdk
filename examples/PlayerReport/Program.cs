// A player's form, and their record and average by year. Needs a paid plan.
//
// Run: DARTS_API_KEY=da_live_... dotnet run --project examples/PlayerReport -- pl_VEB8HM
using DartsApi;

using var darts = new DartsClient();

var id = args.Length > 0 ? args[0] : "pl_VEB8HM";
var player = await darts.Players.GetAsync(id);
var form = (await darts.Players.FormAsync(id, matches: 20)).Row;
var years = await darts.Players.SplitsAsync(id, by: "year");

Console.WriteLine(player.Row.Text("name"));
Console.WriteLine($"Last {form.Text("over")}: won {form.Int("won")}, lost {form.Int("lost")}, average {form.Text("three_dart_avg")}\n");
foreach (var y in years.Row.Rows("splits.year"))
{
    Console.WriteLine($"{y.Text("label")}  won {y.Int("won"),3} of {y.Int("matches"),3}, average {y.Text("three_dart_avg") ?? "not known"}");
}
