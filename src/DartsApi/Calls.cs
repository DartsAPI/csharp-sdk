namespace DartsApi;

/// <summary>Competitions, the calendar, the main tournaments and what is held.</summary>
public sealed class CompetitionsCalls
{
    private readonly DartsClient _client;

    internal CompetitionsCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/competitions</c>: every competition with its tier. Free key.</summary>
    /// <param name="q">Part of a name.</param>
    /// <param name="organiser">Whose events, such as pdc or wdf.</param>
    /// <param name="tier">The kind of event, such as players_championship, european_tour or world_series.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(string? q = null, string? organiser = null, string? tier = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/competitions", new Dictionary<string, object?> { ["q"] = q, ["organiser"] = organiser, ["tier"] = tier, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/competitions/{competition_id}</c>: one competition and its editions.</summary>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string competitionId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/competitions/{competition_id}", new Dictionary<string, object?> { ["competition_id"] = competitionId }, cancel);

    /// <summary><c>GET /v1/organisers</c>: tour bodies and what each runs.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> OrganisersAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/organisers", null, cancel);

    /// <summary><c>GET /v1/calendar</c>: editions across a date range. <c>status</c> is <c>completed</c>, <c>scheduled</c> or <c>no_results_held</c>. Free key.</summary>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="status">Keep to those with this status.</param>
    /// <param name="organiser">Whose events, such as pdc or wdf.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CalendarAsync(Day? from = null, Day? to = null, string? status = null, string? organiser = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/calendar", new Dictionary<string, object?> { ["from"] = from, ["to"] = to, ["status"] = status, ["organiser"] = organiser, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/major-editions</c>: every edition of the main tournaments since 1994, with venue and prize pool. <c>major</c> is a key such as <c>world-championship</c> or <c>premier-league</c>. Free key.</summary>
    /// <param name="major">A main tournament by its key, such as world-championship or premier-league.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MajorsAsync(string? major = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/major-editions", new Dictionary<string, object?> { ["major"] = major }, cancel);

    /// <summary><c>GET /v1/major-editions/{year}</c>: a year's main tournaments, with the prize for each stage.</summary>
    /// <param name="year">A year, such as 2026.</param>
    /// <param name="major">A main tournament by its key, such as world-championship or premier-league.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MajorsInAsync(int year, string? major = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/major-editions/{year}", new Dictionary<string, object?> { ["year"] = year, ["major"] = major }, cancel);

    /// <summary><c>GET /v1/coverage</c>: what is held, measured season by season. Free key.</summary>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CoverageAsync(int? season = null, string? competitionId = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/coverage", new Dictionary<string, object?> { ["season"] = season, ["competition_id"] = competitionId }, cancel);
}

/// <summary>One staging of a competition: the 2026 World Championship, say.</summary>
public sealed class EditionsCalls
{
    private readonly DartsClient _client;

    internal EditionsCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/editions/{edition_id}</c>: the field, the winner and how complete it is.</summary>
    /// <param name="editionId">An edition id, such as ev_EWBK3V.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string editionId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/editions/{edition_id}", new Dictionary<string, object?> { ["edition_id"] = editionId }, cancel);

    /// <summary><c>GET /v1/editions/{edition_id}/standings</c>: league and group tables, Premier League nights included.</summary>
    /// <param name="editionId">An edition id, such as ev_EWBK3V.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StandingsAsync(string editionId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/editions/{edition_id}/standings", new Dictionary<string, object?> { ["edition_id"] = editionId }, cancel);

    /// <summary><c>GET /v1/editions/{edition_id}/outrights</c>: each player's chance of the title and of reaching each round.</summary>
    /// <param name="editionId">An edition id, such as ev_EWBK3V.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TitleChancesAsync(string editionId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/editions/{edition_id}/outrights", new Dictionary<string, object?> { ["edition_id"] = editionId }, cancel);
}

/// <summary>Players: search, profiles, results, form, statistics and head to head.</summary>
public sealed class PlayersCalls
{
    private readonly DartsClient _client;

    internal PlayersCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/players</c>: search and list. Accents are folded, and home nations are <c>gb-eng</c>, <c>gb-sct</c>, <c>gb-wls</c> and <c>gb-nir</c>. Free key.</summary>
    /// <param name="q">Part of a name.</param>
    /// <param name="countryCode">A country, such as nl or gb-eng.</param>
    /// <param name="active">True for players still active only.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SearchAsync(string? q = null, string? countryCode = null, bool? active = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players", new Dictionary<string, object?> { ["q"] = q, ["country_code"] = countryCode, ["active"] = active, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/players/{player_id}</c>: a player's profile and record. Free key.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string playerId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{player_id}", new Dictionary<string, object?> { ["player_id"] = playerId }, cancel);

    /// <summary><c>GET /v1/players/{player_id}/matches</c>: every finished match, newest first. <c>include: "statistics"</c> puts both players' figures on every match.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="organiser">Whose events, such as pdc or wdf.</param>
    /// <param name="opponentId">The other player's id.</param>
    /// <param name="editionId">An edition id, such as ev_EWBK3V.</param>
    /// <param name="tier">The kind of event, such as players_championship, european_tour or world_series.</param>
    /// <param name="include">Statistics for both players' figures on every match.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MatchesAsync(string playerId, Day? from = null, Day? to = null, string? competitionId = null, string? organiser = null, string? opponentId = null, string? editionId = null, string? tier = null, string? include = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{player_id}/matches", new Dictionary<string, object?> { ["player_id"] = playerId, ["from"] = from, ["to"] = to, ["competition_id"] = competitionId, ["organiser"] = organiser, ["opponent_id"] = opponentId, ["edition_id"] = editionId, ["tier"] = tier, ["include"] = include, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/players/{player_id}/form</c>: recent form over 5 to 100 matches (20 when left out), or as it stood on a day with <c>asOf</c>.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="matches">How many matches, 5 to 100. 20 when left out.</param>
    /// <param name="tier">The kind of event, such as players_championship, european_tour or world_series.</param>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="asOf">The form as it stood on this day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FormAsync(string playerId, int? matches = null, string? tier = null, string? competitionId = null, Day? asOf = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{player_id}/form", new Dictionary<string, object?> { ["player_id"] = playerId, ["matches"] = matches, ["tier"] = tier, ["competition_id"] = competitionId, ["as_of"] = asOf }, cancel);

    /// <summary><c>GET /v1/players/{player_id}/splits</c>: the record split by <c>year</c>, <c>tier</c>, <c>race_to</c> or <c>round</c>.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="by">Year, tier, race_to or round.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SplitsAsync(string playerId, string? by = null, Day? from = null, Day? to = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{player_id}/splits", new Dictionary<string, object?> { ["player_id"] = playerId, ["by"] = by, ["from"] = from, ["to"] = to }, cancel);

    /// <summary><c>GET /v1/players/{player_id}/scoring</c>: averages, 180s, checkouts and legs on and against the throw.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ScoringAsync(string playerId, Day? from = null, Day? to = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{player_id}/scoring", new Dictionary<string, object?> { ["player_id"] = playerId, ["from"] = from, ["to"] = to }, cancel);

    /// <summary><c>GET /v1/players/{player_id}/ratings</c>: a player's rating, match by match.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> RatingsAsync(string playerId, Day? from = null, Day? to = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{player_id}/ratings", new Dictionary<string, object?> { ["player_id"] = playerId, ["from"] = from, ["to"] = to }, cancel);

    /// <summary><c>GET /v1/head-to-head</c>: two players' record and meetings. <c>AllAsync()</c> goes through the meetings. Free key.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="opponentId">The other player's id.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> HeadToHeadAsync(string playerId, string opponentId, Day? from = null, Day? to = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/head-to-head", new Dictionary<string, object?> { ["player_id"] = playerId, ["opponent_id"] = opponentId, ["from"] = from, ["to"] = to, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/players/{player_id}/titles</c>: every tournament a player has won and every final lost, newest first, with totals by kind of event and by year. <c>result</c> is <c>won</c> or <c>runner_up</c>.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="tier">The kind of event, such as players_championship, european_tour or world_series.</param>
    /// <param name="result">Won or runner_up.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TitlesAsync(string playerId, Day? from = null, Day? to = null, string? tier = null, string? result = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/players/{player_id}/titles", new Dictionary<string, object?> { ["player_id"] = playerId, ["from"] = from, ["to"] = to, ["tier"] = tier, ["result"] = result, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/leaders</c>: a leaderboard. <c>metric</c> is <c>wins</c>, <c>matches</c> or a statistic such as <c>three_dart_avg</c>, <c>count_180</c> or <c>checkout_pct</c>.</summary>
    /// <param name="metric">The figure, such as three_dart_avg, count_180 or checkout_pct.</param>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="tier">The kind of event, such as players_championship, european_tour or world_series.</param>
    /// <param name="editionId">An edition id, such as ev_EWBK3V.</param>
    /// <param name="round">A round, such as final or last_16.</param>
    /// <param name="minMatches">Matches a player needs to be listed.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LeadersAsync(string? metric = null, int? season = null, string? tier = null, string? editionId = null, string? round = null, int? minMatches = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/leaders", new Dictionary<string, object?> { ["metric"] = metric, ["season"] = season, ["tier"] = tier, ["edition_id"] = editionId, ["round"] = round, ["min_matches"] = minMatches, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/performances</c>: the best single match performances, highest first. <c>metric</c> is <c>three_dart_avg</c> when left out, and also <c>count_180</c>, <c>highest_checkout</c>, <c>checkout_pct</c> and others.</summary>
    /// <param name="metric">The figure, such as three_dart_avg, count_180 or checkout_pct.</param>
    /// <param name="minValue">Keep to performances of this much or more.</param>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="editionId">An edition id, such as ev_EWBK3V.</param>
    /// <param name="tier">The kind of event, such as players_championship, european_tour or world_series.</param>
    /// <param name="round">A round, such as final or last_16.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="minLegs">Keep to matches of this many legs or more.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PerformancesAsync(string? metric = null, double? minValue = null, string? playerId = null, string? competitionId = null, string? editionId = null, string? tier = null, string? round = null, Day? from = null, Day? to = null, int? minLegs = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/performances", new Dictionary<string, object?> { ["metric"] = metric, ["min_value"] = minValue, ["player_id"] = playerId, ["competition_id"] = competitionId, ["edition_id"] = editionId, ["tier"] = tier, ["round"] = round, ["from"] = from, ["to"] = to, ["min_legs"] = minLegs, ["limit"] = limit, ["cursor"] = cursor }, cancel);
}

/// <summary>Results, fixtures, live scores and everything held about one match.</summary>
public sealed class MatchesCalls
{
    private readonly DartsClient _client;

    internal MatchesCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/results/yesterday</c>: every match finished yesterday in UTC. Free key.</summary>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="organiser">Whose events, such as pdc or wdf.</param>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> YesterdayAsync(string? competitionId = null, string? organiser = null, string? playerId = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results/yesterday", new Dictionary<string, object?> { ["competition_id"] = competitionId, ["organiser"] = organiser, ["player_id"] = playerId, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/results</c>: finished matches by date. A free key reads yesterday's, and a paid plan reads further.</summary>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="organiser">Whose events, such as pdc or wdf.</param>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="page">Which page.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ResultsAsync(Day? from = null, Day? to = null, string? competitionId = null, string? organiser = null, string? playerId = null, int? limit = null, int? page = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/results", new Dictionary<string, object?> { ["from"] = from, ["to"] = to, ["competition_id"] = competitionId, ["organiser"] = organiser, ["player_id"] = playerId, ["limit"] = limit, ["page"] = page, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/fixtures</c>: the matches to come. <c>playerId</c> with <c>limit: 1</c> gives a player's next match.</summary>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FixturesAsync(Day? from = null, Day? to = null, string? competitionId = null, string? playerId = null, int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/fixtures", new Dictionary<string, object?> { ["from"] = from, ["to"] = to, ["competition_id"] = competitionId, ["player_id"] = playerId, ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/live</c>: matches in play, with scores, averages and how fresh they are.</summary>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> LiveAsync(string? competitionId = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/live", new Dictionary<string, object?> { ["competition_id"] = competitionId }, cancel);

    /// <summary><c>GET /v1/upsets</c>: the biggest upsets of a day, or of a range of up to 31 days, and why each was one.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="competitionId">A competition id, such as cp_8MAGNP.</param>
    /// <param name="maxChance">Keep to winners who had this chance or less beforehand, in percent.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UpsetsAsync(Day? date = null, Day? from = null, Day? to = null, string? competitionId = null, int? maxChance = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/upsets", new Dictionary<string, object?> { ["date"] = date, ["from"] = from, ["to"] = to, ["competition_id"] = competitionId, ["max_chance"] = maxChance, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/matches/{match_id}</c>: one match in full.</summary>
    /// <param name="matchId">A match id, such as mt_1MR7V3D39Q5CF7P0T4RV.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> GetAsync(string matchId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{match_id}", new Dictionary<string, object?> { ["match_id"] = matchId }, cancel);

    /// <summary><c>GET /v1/matches/{match_id}/preview</c>: form, averages and head to head as they stood before the match.</summary>
    /// <param name="matchId">A match id, such as mt_1MR7V3D39Q5CF7P0T4RV.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PreviewAsync(string matchId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{match_id}/preview", new Dictionary<string, object?> { ["match_id"] = matchId }, cancel);

    /// <summary><c>GET /v1/matches/{match_id}/statistics</c>: each player's averages, 180s, checkouts and legs.</summary>
    /// <param name="matchId">A match id, such as mt_1MR7V3D39Q5CF7P0T4RV.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> StatisticsAsync(string matchId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{match_id}/statistics", new Dictionary<string, object?> { ["match_id"] = matchId }, cancel);

    /// <summary><c>GET /v1/matches/{match_id}/prices</c>: every price reading held for a match, from 2016.</summary>
    /// <param name="matchId">A match id, such as mt_1MR7V3D39Q5CF7P0T4RV.</param>
    /// <param name="market">Keep to one market.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PricesAsync(string matchId, string? market = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{match_id}/prices", new Dictionary<string, object?> { ["match_id"] = matchId, ["market"] = market }, cancel);

    /// <summary><c>GET /v1/changes</c>: everything added or changed since a cursor, oldest first; the last day without one. <c>kind</c> is <c>match</c>, <c>player</c>, <c>event</c> or <c>correction</c>. Keep the last page's <c>next_cursor</c> and pass it as <c>since</c> next time.</summary>
    /// <param name="since">The cursor of the last answer. The last day when left out.</param>
    /// <param name="kind">Match, player, event or correction.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ChangesAsync(string? since = null, string? kind = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/changes", new Dictionary<string, object?> { ["since"] = since, ["kind"] = kind, ["limit"] = limit }, cancel);
}

/// <summary>The Order of Merit and the other official ranking tables.</summary>
public sealed class RankingsCalls
{
    private readonly DartsClient _client;

    internal RankingsCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/order-of-merit</c>: the table on a day, or the newest held. Free key.</summary>
    /// <param name="date">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> OrderOfMeritAsync(Day? date = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/order-of-merit", new Dictionary<string, object?> { ["date"] = date }, cancel);

    /// <summary><c>GET /v1/order-of-merit/seasons</c>: the seasons whose starting list is held, from 2017. Free key.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SeasonsAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/order-of-merit/seasons", null, cancel);

    /// <summary><c>GET /v1/order-of-merit/seasons/{season}</c>: every Tour Card holder at the start of a season.</summary>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SeasonAsync(int season, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/order-of-merit/seasons/{season}", new Dictionary<string, object?> { ["season"] = season }, cancel);

    /// <summary><c>GET /v1/order-of-merit/lists</c>: every other ranking table held, with its seasons. Free key.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListsAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/order-of-merit/lists", null, cancel);

    /// <summary><c>GET /v1/order-of-merit/lists/{list}</c>: one ranking table, such as <c>challenge_tour</c>.</summary>
    /// <param name="list">Which table, such as challenge_tour. Rankings.ListsAsync has them all.</param>
    /// <param name="season">A year, such as 2026.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> ListAsync(string list, int? season = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/order-of-merit/lists/{list}", new Dictionary<string, object?> { ["list"] = list, ["season"] = season }, cancel);
}

/// <summary>Player ratings worked out from results.</summary>
public sealed class RatingsCalls
{
    private readonly DartsClient _client;

    internal RatingsCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/ratings</c>: the current table, and how well it has forecast.</summary>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cursor">Where a page starts, from Meta.Text("next_cursor").</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> TableAsync(int? limit = null, string? cursor = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/ratings", new Dictionary<string, object?> { ["limit"] = limit, ["cursor"] = cursor }, cancel);

    /// <summary><c>GET /v1/ratings/snapshot</c>: the table as it stood on a date, from matches before it only.</summary>
    /// <param name="on">A day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> SnapshotAsync(Day? on = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/ratings/snapshot", new Dictionary<string, object?> { ["on"] = on, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/ratings/movers</c>: the biggest risers and fallers over 7 to 365 days (30 when left out).</summary>
    /// <param name="days">Over how many days, 7 to 365. 30 when left out.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MoversAsync(int? days = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/ratings/movers", new Dictionary<string, object?> { ["days"] = days, ["limit"] = limit }, cancel);
}

/// <summary>Older championships and majors, from before or beside the match archive.</summary>
public sealed class HistoryCalls
{
    private readonly DartsClient _client;

    internal HistoryCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/history/world-championships</c>: the BDO's from 1978 to 2020 and the WDF's of 2023 and 2024. <c>draw</c> is <c>men</c> (when left out) or <c>women</c>. Free key.</summary>
    /// <param name="draw">Men or women.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> WorldChampionshipsAsync(string? draw = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/history/world-championships", new Dictionary<string, object?> { ["draw"] = draw }, cancel);

    /// <summary><c>GET /v1/history/world-championships/{year}</c>: one of them in full, round by round.</summary>
    /// <param name="year">A year, such as 2026.</param>
    /// <param name="draw">Men or women.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> WorldChampionshipAsync(int year, string? draw = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/history/world-championships/{year}", new Dictionary<string, object?> { ["year"] = year, ["draw"] = draw }, cancel);

    /// <summary><c>GET /v1/history/majors</c>: older televised majors, with their dates. Free key.</summary>
    /// <param name="major">A main tournament by its key, such as world-championship or premier-league.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MajorsAsync(string? major = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/history/majors", new Dictionary<string, object?> { ["major"] = major }, cancel);

    /// <summary><c>GET /v1/history/majors/{year}</c>: a year's older majors in full, with averages where published.</summary>
    /// <param name="year">A year, such as 2026.</param>
    /// <param name="major">A main tournament by its key, such as world-championship or premier-league.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MajorsInAsync(int year, string? major = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/history/majors/{year}", new Dictionary<string, object?> { ["year"] = year, ["major"] = major }, cancel);
}

/// <summary>The model: what each player's results say about a match.</summary>
public sealed class ProbabilityCalls
{
    private readonly DartsClient _client;

    internal ProbabilityCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/probability</c>: any two players over any length: legs: 6, or format: "sets", sets: 4, legs: 3.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="opponentId">The other player's id.</param>
    /// <param name="legs">The legs that win the match, or each set.</param>
    /// <param name="sets">The sets that win the match.</param>
    /// <param name="format">Legs or sets.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> PairingAsync(string playerId, string opponentId, int? legs = null, int? sets = null, string? format = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/probability", new Dictionary<string, object?> { ["player_id"] = playerId, ["opponent_id"] = opponentId, ["legs"] = legs, ["sets"] = sets, ["format"] = format }, cancel);

    /// <summary><c>GET /v1/matches/{match_id}/probability</c>: the same for a real match, as things stood before it.</summary>
    /// <param name="matchId">A match id, such as mt_1MR7V3D39Q5CF7P0T4RV.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MatchAsync(string matchId, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/matches/{match_id}/probability", new Dictionary<string, object?> { ["match_id"] = matchId }, cancel);

    /// <summary><c>GET /v1/props/180s</c>: how many 180s a pairing is expected to bring.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="opponentId">The other player's id.</param>
    /// <param name="line">A number of 180s, such as 6.5.</param>
    /// <param name="legs">The legs that win the match, or each set.</param>
    /// <param name="sets">The sets that win the match.</param>
    /// <param name="format">Legs or sets.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> MaximumsAsync(string playerId, string opponentId, double? line = null, int? legs = null, int? sets = null, string? format = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/props/180s", new Dictionary<string, object?> { ["player_id"] = playerId, ["opponent_id"] = opponentId, ["line"] = line, ["legs"] = legs, ["sets"] = sets, ["format"] = format }, cancel);

    /// <summary><c>GET /v1/props/finishing</c>: the chance of a big checkout or a nine-darter.</summary>
    /// <param name="playerId">A player id, such as pl_VEB8HM.</param>
    /// <param name="opponentId">The other player's id.</param>
    /// <param name="legs">The legs that win the match, or each set.</param>
    /// <param name="sets">The sets that win the match.</param>
    /// <param name="format">Legs or sets.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FinishingAsync(string playerId, string opponentId, int? legs = null, int? sets = null, string? format = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/props/finishing", new Dictionary<string, object?> { ["player_id"] = playerId, ["opponent_id"] = opponentId, ["legs"] = legs, ["sets"] = sets, ["format"] = format }, cancel);
}

/// <summary>How past match prices compared with what happened, from 2016.</summary>
public sealed class MarketsCalls
{
    private readonly DartsClient _client;

    internal MarketsCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/markets/calibration</c>: implied probability against what happened, in bands of 5 or 10 points.</summary>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="bucket">The width of the bands, 5 or 10 points.</param>
    /// <param name="tier">The kind of event, such as players_championship, european_tour or world_series.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> CalibrationAsync(Day? from = null, Day? to = null, int? bucket = null, string? tier = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/markets/calibration", new Dictionary<string, object?> { ["from"] = from, ["to"] = to, ["bucket"] = bucket, ["tier"] = tier }, cancel);

    /// <summary><c>GET /v1/markets/favourites</c>: how often favourites won, by price and match length.</summary>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="tier">The kind of event, such as players_championship, european_tour or world_series.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FavouritesAsync(Day? from = null, Day? to = null, string? tier = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/markets/favourites", new Dictionary<string, object?> { ["from"] = from, ["to"] = to, ["tier"] = tier }, cancel);

    /// <summary><c>GET /v1/markets/upsets</c>: the longest-priced winners, and how often outsiders won.</summary>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="minPrice">Keep to winners at this price or longer.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UpsetsAsync(Day? from = null, Day? to = null, double? minPrice = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/markets/upsets", new Dictionary<string, object?> { ["from"] = from, ["to"] = to, ["min_price"] = minPrice, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/markets/value</c>: past matches where the model and the market disagreed, and which was right.</summary>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="edge">How far apart the model and the market were, at least.</param>
    /// <param name="limit">Rows a page, up to 200.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> DisagreementsAsync(Day? from = null, Day? to = null, double? edge = null, int? limit = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/markets/value", new Dictionary<string, object?> { ["from"] = from, ["to"] = to, ["edge"] = edge, ["limit"] = limit }, cancel);

    /// <summary><c>GET /v1/markets/formats</c>: how the length of a match changes how often the favourite wins.</summary>
    /// <param name="from">The first day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="to">The last day, as text such as 2026-01-31, a DateOnly or a DateTime.</param>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> FormatsAsync(Day? from = null, Day? to = null, CancellationToken cancel = default) =>
        _client.GetAsync("/v1/markets/formats", new Dictionary<string, object?> { ["from"] = from, ["to"] = to }, cancel);
}

/// <summary>The key's own figures.</summary>
public sealed class AccountCalls
{
    private readonly DartsClient _client;

    internal AccountCalls(DartsClient client) => _client = client;

    /// <summary><c>GET /v1/usage</c>: the plan, what it reaches, its limits and what is left of them. Free key.</summary>
    /// <param name="cancel">Stops the call.</param>
    public Task<Answer> UsageAsync(CancellationToken cancel = default) =>
        _client.GetAsync("/v1/usage", null, cancel);
}
