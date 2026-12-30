# Darts API: C# client

The official C# and .NET client for the [Darts API](https://dartsapi.com): darts results back to 1994, with three-dart averages, 180s, checkouts, player statistics, head to head, ratings, the Order of Merit, fixtures and live scores.

[Website](https://dartsapi.com) · [Documentation](https://dartsapi.com/documentation) · [Get a free key](https://dartsapi.com/free-api-key) · [Plans](https://dartsapi.com/pricing) · [Support](https://dartsapi.com/support)

```csharp
using DartsApi;

using var darts = new DartsClient("da_live_...");

await foreach (var match in (await darts.Matches.YesterdayAsync()).AllAsync())
{
    Console.WriteLine($"{match.Text("winner.name")} beat {match.Text("loser.name")} in the {match.Text("event.name")}");
}
```

That runs on the free key.

## Contents

- [What the data covers](#what-the-data-covers)
- [Install](#install)
- [Quick start](#quick-start)
- [What the free key opens](#what-the-free-key-opens)
- [Recipes](#recipes): [find a player](#find-a-player) · [head to head](#head-to-head) · [averages, 180s and checkouts](#averages-180s-and-checkouts) · [the Order of Merit](#the-order-of-merit) · [fixtures and live scores](#fixtures-and-live-scores) · [several calls at once](#several-calls-at-once) · [keep a copy in sync](#keep-a-copy-in-sync)
- [Every endpoint](#every-endpoint)
- [Paging](#paging)
- [Errors](#errors)
- [Limits and retries](#limits-and-retries)
- [Settings](#settings)
- [Questions](#questions)

## What the data covers

| | |
|---|---|
| **Results** | Matches from 1994 to yesterday: the tour, the World Championship and other majors, the women's, youth, development and regional events |
| **Statistics** | Three-dart average, first nine, 180s, 140s, checkout percentage, highest checkout, legs won with and against the throw |
| **Players** | Profiles, records, form, splits by year, event level, match length and round, and head to head |
| **Rankings** | The Order of Merit day by day, each season's starting list, and the other ranking tables |
| **Ratings** | A rating for every established player, its history, and the table as it stood on any date |
| **Tournaments** | Every edition of the main tournaments since 1994, with dates, venue, field and prize money |
| **History** | World championships back to 1978 and older televised majors, round by round |
| **Now** | Fixtures with start times, and live scores with averages |

The [coverage page](https://dartsapi.com/documentation/endpoints/coverage) says what is held, season by season.

## Install

In your project's folder, put the client in a folder next to it and add a reference:

```bash
git clone --branch v1.0.0 https://github.com/DartsAPI/csharp-sdk ../dartsapi
dotnet add reference ../dartsapi/src/DartsApi/DartsApi.csproj
```

.NET 8 or newer. The client uses the standard library and nothing else, so it brings no packages with it.

## Quick start

1. Get a [free key](https://dartsapi.com/free-api-key). No card is needed.
2. Set it as `DARTS_API_KEY`, or pass it to `new DartsClient("da_live_...")`.
3. Ask for something:

```csharp
using DartsApi;

using var darts = new DartsClient();

var oom = await darts.Rankings.OrderOfMeritAsync();
foreach (var row in oom.Row.Rows("table").Take(16))
{
    Console.WriteLine($"{row.Int("position"),3} {row.Text("name")} £{row.Int("prize_money_gbp"):N0}");
}
```

One client is enough for a whole program, and many tasks can use it at once. An answer holds the data, and also tells you about the call. A dot in a name goes inside: `Text("winner.name")`. A field that is missing, or that is not known, is `null`:

```csharp
var player = await darts.Players.GetAsync("pl_VEB8HM");
Console.WriteLine($"{player.Row.Text("name")} won {player.Row.Number("record.win_pct")}%");
Console.WriteLine(player.Meta);                          // paging, and what your plan reaches
Console.WriteLine(player.Row.Part("record"));            // any part of it as JSON
Console.WriteLine(darts.Limits.AllowanceRemaining);      // calls left
```

What a call must have goes first. Everything else is a named argument: `from: "2026-01-01", limit: 20`. A day can be text, a `DateOnly` or a `DateTime`.

To read an answer into a type of your own, `player_id` becomes `PlayerId` by itself:

```csharp
var found = await darts.Players.SearchAsync("littler");
foreach (var p in found.As<List<Player>>()!)
{
    Console.WriteLine($"{p.Name} ({p.CountryCode}) {p.PlayerId}");
}

record Player(string PlayerId, string Name, string? CountryCode);
```

There are more ready-to-run programs in [`examples/`](examples).

## What the free key opens

15 of the 53 endpoints here, marked **Free** in [the table below](#every-endpoint), at 60 calls a minute and 50 a day. Match results on it are yesterday's (UTC). Rankings, tournaments, history lists and player search are open too.

A call your plan does not reach throws `UpgradeRequiredException`, says which plan opens it, and is not counted.

## Recipes

### Find a player

```csharp
foreach (var p in (await darts.Players.SearchAsync("van gerwen")).Rows)
{
    Console.WriteLine($"{p.Text("player_id")} {p.Text("name")} {p.Text("country_code")}");
}
```

Accents and spellings such as "van" are handled for you. Every list and match gives the same `player_id`, so you only look it up once.

### Head to head

```csharp
var rivalry = await darts.Players.HeadToHeadAsync("pl_VEB8HM", "pl_PMAW5J");
foreach (var p in rivalry.Row.Rows("players"))
{
    Console.WriteLine($"{p.Text("name")}: {p.Int("wins")} wins");
}
await foreach (var m in rivalry.AllAsync())
{
    Console.WriteLine($"{m.Text("played_on")} {m.Text("winner.name")} {m.Int("winner.score")}-{m.Int("loser.score")} {m.Text("event.name")}");
}
```

### Averages, 180s and checkouts

```csharp
var figures = (await darts.Players.ScoringAsync("pl_VEB8HM", from: "2026-01-01")).Row.Part("statistics");
Console.WriteLine($"Average {figures.Number("scoring.three_dart_avg.value")}, 180s a match {figures.Number("big_scores.count_180.per_match")}, checkouts {figures.Number("finishing.checkout_pct.value")}%");

// One match
foreach (var p in (await darts.Matches.StatisticsAsync("mt_1MR7V3D39Q5CF7P0T4RV")).Row.Rows("players"))
{
    Console.WriteLine($"{p.Text("name")} {p.Number("statistics.scoring.three_dart_avg")}");
}

// The season's best averages
foreach (var row in (await darts.Players.LeadersAsync("three_dart_avg", season: 2026, limit: 10)).Rows)
{
    Console.WriteLine($"{row.Int("position")} {row.Text("name")} {row.Number("three_dart_avg")}");
}
```

### The Order of Merit

```csharp
// The newest. Give a date for an earlier one that is held
var newest = await darts.Rankings.OrderOfMeritAsync();
Console.WriteLine($"{newest.Row.Text("date")}: {newest.Row.Rows("table")[0].Text("name")} leads");

// One of the other tables
var challenge = await darts.Rankings.ListAsync("challenge_tour", season: 2026);
Console.WriteLine(challenge);
```

### Fixtures and live scores

```csharp
var next = await darts.Matches.FixturesAsync(playerId: "pl_VEB8HM", limit: 1);
Console.WriteLine($"{next.Rows.Count} match coming up");

var live = await darts.Matches.LiveAsync();
Console.WriteLine($"{live.Rows.Count} in play, read {live.Meta.Part("freshness")}");      // how fresh the scores are
```

### Several calls at once

One client can answer several tasks at once. When the minute's limit is reached, each waits and tries again:

```csharp
string[] ids = ["pl_VEB8HM", "pl_PMAW5J", "pl_47SWAC"];
var players = await Task.WhenAll(ids.Select(id => darts.Players.GetAsync(id)));
Console.WriteLine(string.Join(", ", players.Select(p => p.Row.Text("name"))));
```

### Keep a copy in sync

`ChangesAsync` gives everything added or corrected since you last asked:

```csharp
string? since = null;      // the cursor you kept last time
await foreach (var page in (await darts.Matches.ChangesAsync(since: since, limit: 200)).PagesAsync())
{
    foreach (var change in page.Rows)
    {
        Console.WriteLine($"{change.Text("kind")} {change.Text("change")} {change.Text("id")}");      // into your own database here
    }
    since = page.Meta.Text("next_cursor");      // keep it once the page is dealt with
}
Console.WriteLine($"Next time from {since}");
```

## Every endpoint

Each endpoint links to its own page in the documentation, with every parameter and a real answer. **Paid** is any plan, **Live** any plan with live scores, **Analyst** the Analyst plan, which adds the probability model.

### Competitions and calendar

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Competitions.ListAsync` | [`GET /v1/competitions`](https://dartsapi.com/documentation/endpoints/competitions) | Every competition with its tier | Free |
| `Competitions.GetAsync` | [`GET /v1/competitions/{competition_id}`](https://dartsapi.com/documentation/endpoints/competition) | One competition and its editions | Paid |
| `Competitions.OrganisersAsync` | [`GET /v1/organisers`](https://dartsapi.com/documentation/endpoints/organisers) | Tour bodies and what each runs | Paid |
| `Competitions.CalendarAsync` | [`GET /v1/calendar`](https://dartsapi.com/documentation/endpoints/calendar) | Editions across a date range | Free |
| `Competitions.MajorsAsync` | [`GET /v1/major-editions`](https://dartsapi.com/documentation/endpoints/major-editions) | Every edition of the main tournaments since 1994, with venue and prize pool | Free |
| `Competitions.MajorsInAsync` | [`GET /v1/major-editions/{year}`](https://dartsapi.com/documentation/endpoints/major-edition-year) | A year's main tournaments, with the prize for each stage | Paid |
| `Competitions.CoverageAsync` | [`GET /v1/coverage`](https://dartsapi.com/documentation/endpoints/coverage) | What is held, measured season by season | Free |

### Matches, results and live scores

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Matches.YesterdayAsync` | [`GET /v1/results/yesterday`](https://dartsapi.com/documentation/endpoints/results-yesterday) | Every match finished yesterday in UTC | Free |
| `Matches.ResultsAsync` | [`GET /v1/results`](https://dartsapi.com/documentation/endpoints/results) | Finished matches by date | Free |
| `Matches.FixturesAsync` | [`GET /v1/fixtures`](https://dartsapi.com/documentation/endpoints/fixtures) | The matches to come | Paid |
| `Matches.LiveAsync` | [`GET /v1/live`](https://dartsapi.com/documentation/endpoints/live) | Matches in play, with scores, averages and how fresh they are | Live |
| `Matches.UpsetsAsync` | [`GET /v1/upsets`](https://dartsapi.com/documentation/endpoints/upsets) | The biggest upsets of a day, or of a range of up to 31 days, and why each was one | Analyst |
| `Matches.GetAsync` | [`GET /v1/matches/{match_id}`](https://dartsapi.com/documentation/endpoints/match) | One match in full | Paid |
| `Matches.PreviewAsync` | [`GET /v1/matches/{match_id}/preview`](https://dartsapi.com/documentation/endpoints/match-preview) | Form, averages and head to head as they stood before the match | Paid |
| `Matches.StatisticsAsync` | [`GET /v1/matches/{match_id}/statistics`](https://dartsapi.com/documentation/endpoints/match-statistics) | Each player's averages, 180s, checkouts and legs | Paid |
| `Matches.PricesAsync` | [`GET /v1/matches/{match_id}/prices`](https://dartsapi.com/documentation/endpoints/match-prices) | Every price reading held for a match, from 2016 | Paid |
| `Matches.ChangesAsync` | [`GET /v1/changes`](https://dartsapi.com/documentation/endpoints/changes) | Everything added or changed since a cursor, oldest first; the last day without one | Paid |

### Players

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Players.SearchAsync` | [`GET /v1/players`](https://dartsapi.com/documentation/endpoints/players) | Search and list | Free |
| `Players.GetAsync` | [`GET /v1/players/{player_id}`](https://dartsapi.com/documentation/endpoints/player) | A player's profile and record | Free |
| `Players.MatchesAsync` | [`GET /v1/players/{player_id}/matches`](https://dartsapi.com/documentation/endpoints/player-matches) | Every finished match, newest first | Paid |
| `Players.FormAsync` | [`GET /v1/players/{player_id}/form`](https://dartsapi.com/documentation/endpoints/player-form) | Recent form over 5 to 100 matches (20 when left out) | Paid |
| `Players.SplitsAsync` | [`GET /v1/players/{player_id}/splits`](https://dartsapi.com/documentation/endpoints/player-splits) | The record split by `year`, `tier`, `race_to` or `round` | Paid |
| `Players.ScoringAsync` | [`GET /v1/players/{player_id}/scoring`](https://dartsapi.com/documentation/endpoints/player-scoring) | Averages, 180s, checkouts and legs on and against the throw | Paid |
| `Players.RatingsAsync` | [`GET /v1/players/{player_id}/ratings`](https://dartsapi.com/documentation/endpoints/player-ratings) | A player's rating, match by match | Paid |
| `Players.HeadToHeadAsync` | [`GET /v1/head-to-head`](https://dartsapi.com/documentation/endpoints/head-to-head) | Two players' record and meetings | Free |
| `Players.TitlesAsync` | [`GET /v1/players/{player_id}/titles`](https://dartsapi.com/documentation/endpoints/player-titles) | Every tournament a player has won and every final lost, with totals by kind of event and by year | Paid |
| `Players.LeadersAsync` | [`GET /v1/leaders`](https://dartsapi.com/documentation/endpoints/leaders) | A leaderboard | Paid |
| `Players.PerformancesAsync` | [`GET /v1/performances`](https://dartsapi.com/documentation/endpoints/performances) | The best single match performances: averages, 180s, checkouts and more | Paid |

### Rankings

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Rankings.OrderOfMeritAsync` | [`GET /v1/order-of-merit`](https://dartsapi.com/documentation/endpoints/oom-table) | The table on a day, or the newest held | Free |
| `Rankings.SeasonsAsync` | [`GET /v1/order-of-merit/seasons`](https://dartsapi.com/documentation/endpoints/oom-seasons) | The seasons whose starting list is held, from 2017 | Free |
| `Rankings.SeasonAsync` | [`GET /v1/order-of-merit/seasons/{season}`](https://dartsapi.com/documentation/endpoints/oom-season) | Every Tour Card holder at the start of a season | Paid |
| `Rankings.ListsAsync` | [`GET /v1/order-of-merit/lists`](https://dartsapi.com/documentation/endpoints/oom-lists) | Every other ranking table held, with its seasons | Free |
| `Rankings.ListAsync` | [`GET /v1/order-of-merit/lists/{list}`](https://dartsapi.com/documentation/endpoints/oom-list) | One ranking table, such as `challenge_tour` | Paid |

### Ratings

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Ratings.TableAsync` | [`GET /v1/ratings`](https://dartsapi.com/documentation/endpoints/ratings) | The current table, and how well it has forecast | Paid |
| `Ratings.SnapshotAsync` | [`GET /v1/ratings/snapshot`](https://dartsapi.com/documentation/endpoints/ratings-snapshot) | The table as it stood on a date, from matches before it only | Analyst |
| `Ratings.MoversAsync` | [`GET /v1/ratings/movers`](https://dartsapi.com/documentation/endpoints/ratings-movers) | The biggest risers and fallers over 7 to 365 days (30 when left out) | Paid |

### Editions

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Editions.GetAsync` | [`GET /v1/editions/{edition_id}`](https://dartsapi.com/documentation/endpoints/edition) | The field, the winner and how complete it is | Paid |
| `Editions.StandingsAsync` | [`GET /v1/editions/{edition_id}/standings`](https://dartsapi.com/documentation/endpoints/edition-standings) | League and group tables, Premier League nights included | Paid |
| `Editions.TitleChancesAsync` | [`GET /v1/editions/{edition_id}/outrights`](https://dartsapi.com/documentation/endpoints/edition-outrights) | Each player's chance of the title and of reaching each round | Analyst |

### History

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `History.WorldChampionshipsAsync` | [`GET /v1/history/world-championships`](https://dartsapi.com/documentation/endpoints/history-championships) | The BDO's from 1978 to 2020 and the WDF's of 2023 and 2024 | Free |
| `History.WorldChampionshipAsync` | [`GET /v1/history/world-championships/{year}`](https://dartsapi.com/documentation/endpoints/history-championship) | One of them in full, round by round | Paid |
| `History.MajorsAsync` | [`GET /v1/history/majors`](https://dartsapi.com/documentation/endpoints/history-majors) | Older televised majors, with their dates | Free |
| `History.MajorsInAsync` | [`GET /v1/history/majors/{year}`](https://dartsapi.com/documentation/endpoints/history-major) | A year's older majors in full, with averages where published | Paid |

### Probability

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Probability.PairingAsync` | [`GET /v1/probability`](https://dartsapi.com/documentation/endpoints/probability) | Any two players over any length: `legs: 6`, or `format: "sets", sets: 4, legs: 3` | Analyst |
| `Probability.MatchAsync` | [`GET /v1/matches/{match_id}/probability`](https://dartsapi.com/documentation/endpoints/match-probability) | The same for a real match, as things stood before it | Analyst |
| `Probability.MaximumsAsync` | [`GET /v1/props/180s`](https://dartsapi.com/documentation/endpoints/props-180s) | How many 180s a pairing is expected to bring | Analyst |
| `Probability.FinishingAsync` | [`GET /v1/props/finishing`](https://dartsapi.com/documentation/endpoints/props-finishing) | The chance of a big checkout or a nine-darter | Analyst |

### Past prices

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Markets.CalibrationAsync` | [`GET /v1/markets/calibration`](https://dartsapi.com/documentation/endpoints/markets-calibration) | Implied probability against what happened, in bands of 5 or 10 points | Paid |
| `Markets.FavouritesAsync` | [`GET /v1/markets/favourites`](https://dartsapi.com/documentation/endpoints/markets-favourites) | How often favourites won, by price and match length | Paid |
| `Markets.UpsetsAsync` | [`GET /v1/markets/upsets`](https://dartsapi.com/documentation/endpoints/markets-upsets) | The longest-priced winners, and how often outsiders won | Paid |
| `Markets.DisagreementsAsync` | [`GET /v1/markets/value`](https://dartsapi.com/documentation/endpoints/markets-value) | Past matches where the model and the market disagreed, and which was right | Analyst |
| `Markets.FormatsAsync` | [`GET /v1/markets/formats`](https://dartsapi.com/documentation/endpoints/markets-formats) | How the length of a match changes how often the favourite wins | Paid |

### Your key

| Call | Endpoint | What it gives | Plan |
|---|---|---|---|
| `Account.UsageAsync` | [`GET /v1/usage`](https://dartsapi.com/documentation/endpoints/usage) | The plan, what it reaches, its limits and what is left of them | Free |

## Paging

Lists come a page at a time, 50 rows each, or up to 200 with `limit`. `Rows` gives the page you have. `AllAsync` goes through every page, each asked for as it is reached, and `TakeAsync` gives the first so many:

```csharp
var matches = await darts.Players.MatchesAsync("pl_VEB8HM");
Console.WriteLine(matches.Rows.Count);                   // this page
Console.WriteLine((await matches.TakeAsync(100)).Count); // the last 100 matches

await foreach (var m in matches.AllAsync())              // every match
{
    Console.WriteLine($"{m.Text("played_on")} {m.Text("event.name")}");
}
```

Each page is one call.

## Errors

Every exception extends `DartsApiException`. Those the API sends are also an `ApiException`, with `Status`, `Code`, `RequestId` and everything the API said in `Details`.

| Exception | When |
|---|---|
| `AuthenticationException` | No key, or one the API does not know |
| `UpgradeRequiredException` | The endpoint is on a bigger plan (`PlanNeeded` names it), or the date is outside your plan's window |
| `NotFoundException` | No such player, match, competition or edition |
| `InvalidRequestException` | A parameter is missing, malformed or unknown; the message names it |
| `RateLimitException` | Too many calls this minute, and the retries ran out |
| `AllowanceUsedException` | The day's or month's calls are spent |
| `NotReadyException` | The ratings are being rebuilt |
| `ServerException` | Something went wrong on the API's side |
| `NoAnswerException` | No answer came back |

```csharp
try
{
    var match = await darts.Matches.GetAsync("mt_1MR7V3D39Q5CF7P0T4RV");
    Console.WriteLine(match.Row.Text("winner.name"));
}
catch (NotFoundException)
{
    Console.WriteLine("No such match");
}
catch (UpgradeRequiredException e)
{
    Console.WriteLine($"{e.Message} Plan needed: {e.PlanNeeded}");
}
catch (DartsApiException e)
{
    Console.WriteLine($"Try again later: {e.Message}");      // anything else, a lost connection included
}
```

The API's own list is on the [errors page](https://dartsapi.com/documentation/guides/errors).

## Limits and retries

- Over the minute's limit, the client waits as long as the API asks, then tries again.
- Server errors and lost connections are tried twice more, with a growing wait.
- A spent allowance, a bad request or a missing plan is thrown at once.
- `darts.Limits` holds the limits from the last answer, and `darts.Account.UsageAsync()` reads them in full.

The limits for each plan are on the [rate limits page](https://dartsapi.com/documentation/guides/rate-limits).

## Settings

```csharp
var patient = new DartsClient(options: new DartsClientOptions
{
    Timeout = TimeSpan.FromSeconds(30),            // for one call
    MaxRetries = 2,
    MaxRetryDelay = TimeSpan.FromMinutes(1),       // a longer wait is an exception instead
    Handler = null,                                // your own HttpMessageHandler, for a proxy
});
Console.WriteLine(patient);
```

Any path can also be asked for directly:

```csharp
var form = await darts.GetAsync("/v1/players/{player_id}/form", new Dictionary<string, object?> { ["player_id"] = "pl_VEB8HM" });
Console.WriteLine($"{form.Row.Int("won")} won");
```

## Questions

**Is there a free darts API?** Yes. A [free key](https://dartsapi.com/free-api-key) reads yesterday's results, the Order of Merit, player profiles, tournaments and history lists, with no card.

**Does it have live darts scores?** Yes, on the plans with live scores, through `darts.Matches.LiveAsync()`. Each answer says how old the scores are.

**How far back do results go?** To 1994 for matches, and to 1978 for world championships.

**Which fields does an answer have?** Each call's page in the [documentation](https://dartsapi.com/documentation) shows a real answer. Read it with `Text`, `Int`, `Number` and `Bool`, or into a type of your own with `As`.

**Does it work in ASP.NET, Blazor and Unity?** It fits any program on .NET 8 or newer, so ASP.NET and Blazor on the server, yes. Register one client: `services.AddSingleton(new DartsClient())`. In Blazor WebAssembly the key would reach every visitor, so ask from the server there. Unity does not run .NET 8.

**Is there a client for another language?** Yes: [Python](https://github.com/DartsAPI/python-sdk), [JavaScript](https://github.com/DartsAPI/javascript-sdk), [PHP](https://github.com/DartsAPI/php-sdk), [Java](https://github.com/DartsAPI/java-sdk), [Go](https://github.com/DartsAPI/go-sdk) and [R](https://github.com/DartsAPI/r-sdk).

**Can an AI assistant use it?** Yes. The API has its own [MCP server](https://dartsapi.com/documentation/mcp) for Claude and other assistants.

**Something is wrong or missing.** For the data or your account, use the [support page](https://dartsapi.com/support) and quote the `RequestId`. For this client, open an [issue](https://github.com/DartsAPI/csharp-sdk/issues).

## Licence

The code is MIT licensed, see [LICENSE](LICENSE). The data is under the [API's terms](https://dartsapi.com/terms).
