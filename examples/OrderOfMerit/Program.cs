// The top of the Order of Merit today. Works on the free key.
//
// Run: DARTS_API_KEY=da_live_... dotnet run --project examples/OrderOfMerit
using DartsApi;

using var darts = new DartsClient();

var oom = await darts.Rankings.OrderOfMeritAsync();
Console.WriteLine($"Order of Merit, {oom.Row.Text("date")}\n");
foreach (var row in oom.Row.Rows("table").Take(32))
{
    Console.WriteLine($"{row.Int("position"),3}  {row.Text("name"),-28} £{row.Int("prize_money_gbp"),9:N0}");
}
