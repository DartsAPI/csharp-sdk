using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DartsApi;

/// <summary>Settings of a <see cref="DartsClient"/>. Leave out what is not needed.</summary>
public sealed class DartsClientOptions
{
    /// <summary>How long one call may take. 30 seconds when left out.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>How often a call is tried again after the minute's limit, a server error or a lost connection. 2 when left out.</summary>
    public int MaxRetries { get; init; } = 2;

    /// <summary>The longest wait before another try. A longer one is an exception instead. A minute when left out.</summary>
    public TimeSpan MaxRetryDelay { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>A handler of your own to send the calls through, such as one with a proxy. It stays yours to dispose of.</summary>
    public HttpMessageHandler? Handler { get; init; }

    /// <summary>Another address, such as a test server.</summary>
    public string BaseUrl { get; init; } = DartsClient.DefaultBaseUrl;
}

/// <summary>
/// Asks the Darts API. Make one and share it: many tasks can use it at once.
/// Every endpoint hangs off one of the groups below, and <see cref="GetAsync"/> reaches any path directly.
/// </summary>
public sealed partial class DartsClient : IDisposable
{
    /// <summary>Where the Darts API answers.</summary>
    public const string DefaultBaseUrl = "https://api.dartsapi.com";

    /// <summary>The version of this package.</summary>
    public const string Version = "1.0.0";

    private readonly string _key;
    private readonly string _baseUrl;
    private readonly DartsClientOptions _options;
    private readonly HttpClient _http;
    private volatile Limits _limits = new(null);

    // The tests put a clock of their own here.
    internal Func<TimeSpan, CancellationToken, Task> Sleep = Task.Delay;

    /// <summary>Makes a client.</summary>
    /// <param name="apiKey">Your key. Read from the environment variable DARTS_API_KEY when left out. Get a free one at https://dartsapi.com/free-api-key</param>
    /// <param name="options">Settings, for those who need others.</param>
    /// <exception cref="DartsApiException">There is no key.</exception>
    public DartsClient(string? apiKey = null, DartsClientOptions? options = null)
    {
        _key = (apiKey ?? Environment.GetEnvironmentVariable("DARTS_API_KEY") ?? "").Trim();
        if (_key.Length == 0)
        {
            throw new DartsApiException("No API key: pass it to new DartsClient(\"...\"), or set DARTS_API_KEY. Get a free key at https://dartsapi.com/free-api-key");
        }
        _options = options ?? new DartsClientOptions();
        _baseUrl = _options.BaseUrl.TrimEnd('/');
        // A redirect is never followed, so the key only ever goes to the API.
        _http = new HttpClient(_options.Handler ?? new SocketsHttpHandler { AllowAutoRedirect = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5) }, _options.Handler is null)
        {
            Timeout = System.Threading.Timeout.InfiniteTimeSpan,
        };
        Competitions = new CompetitionsCalls(this);
        Editions = new EditionsCalls(this);
        Players = new PlayersCalls(this);
        Matches = new MatchesCalls(this);
        Rankings = new RankingsCalls(this);
        Ratings = new RatingsCalls(this);
        History = new HistoryCalls(this);
        Probability = new ProbabilityCalls(this);
        Markets = new MarketsCalls(this);
        Account = new AccountCalls(this);
    }

    /// <summary>Competitions, the calendar, the main tournaments and what is held.</summary>
    public CompetitionsCalls Competitions { get; }

    /// <summary>One staging of a competition: the 2026 World Championship, say.</summary>
    public EditionsCalls Editions { get; }

    /// <summary>Players: search, profiles, results, form, statistics and head to head.</summary>
    public PlayersCalls Players { get; }

    /// <summary>Results, fixtures, live scores and everything held about one match.</summary>
    public MatchesCalls Matches { get; }

    /// <summary>The Order of Merit and the other official ranking tables.</summary>
    public RankingsCalls Rankings { get; }

    /// <summary>Player ratings worked out from results.</summary>
    public RatingsCalls Ratings { get; }

    /// <summary>Older championships and majors, from before or beside the match archive.</summary>
    public HistoryCalls History { get; }

    /// <summary>The model: what each player's results say about a match.</summary>
    public ProbabilityCalls Probability { get; }

    /// <summary>How past match prices compared with what happened, from 2016.</summary>
    public MarketsCalls Markets { get; }

    /// <summary>The key's own figures.</summary>
    public AccountCalls Account { get; }

    /// <summary>The limits as the last answer reported them. Every figure is null before the first call.</summary>
    public Limits Limits => _limits;

    /// <summary>Says where the client asks, and never shows the key.</summary>
    public override string ToString() => $"DartsClient({_baseUrl})";

    /// <summary>Closes the connections.</summary>
    public void Dispose() => _http.Dispose();

    /// <summary>Asks for any path of the API. Names in braces are filled from the parameters, and null is never sent.</summary>
    /// <param name="path">Such as <c>/v1/competitions/{competition_id}</c>.</param>
    /// <param name="parameters">The parameters, under the API's own names.</param>
    /// <param name="cancel">Stops the call, and any wait before another try.</param>
    /// <exception cref="ApiException">The API sent an error. The kinds of it say which.</exception>
    /// <exception cref="NoAnswerException">No answer came back.</exception>
    public async Task<Answer> GetAsync(string path, IReadOnlyDictionary<string, object?>? parameters = null, CancellationToken cancel = default)
    {
        parameters ??= new Dictionary<string, object?>();
        var address = Address(path, parameters);
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return await AskAsync(address, path, parameters, cancel).ConfigureAwait(false);
            }
            catch (DartsApiException e) when (WaitAfter(e, attempt) is { } wait)
            {
                await Sleep(wait, cancel).ConfigureAwait(false);
            }
        }
    }

    internal string Address(string path, IReadOnlyDictionary<string, object?> parameters)
    {
        var used = new HashSet<string>();
        var filled = Braces().Replace(path, m =>
        {
            var name = m.Groups[1].Value;
            used.Add(name);
            var value = Text(parameters.GetValueOrDefault(name));
            return value.Length > 0 ? Uri.EscapeDataString(value) : throw new ArgumentException($"{name} is required for this call.");
        });
        var query = string.Join('&', parameters.Where(p => p.Value is not null && !used.Contains(p.Key)).Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(Text(p.Value))}"));
        return _baseUrl + "/" + filled.TrimStart('/') + (query.Length > 0 ? "?" + query : "");
    }

    private static string Text(object? value) => value switch
    {
        null => "",
        string s => s,
        bool b => b ? "true" : "false",
        DateTime d => new Day(d).ToString(),
        DateOnly d => new Day(d).ToString(),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        IEnumerable<string> many => string.Join(',', many),
        _ => value.ToString() ?? "",
    };

    private async Task<Answer> AskAsync(string address, string path, IReadOnlyDictionary<string, object?> parameters, CancellationToken cancel)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _key);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.TryAddWithoutValidation("User-Agent", $"dartsapi-csharp/{Version} dotnet/{Environment.Version}");
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        stop.CancelAfter(_options.Timeout);
        HttpResponseMessage got;
        byte[] body;
        try
        {
            got = await _http.SendAsync(request, HttpCompletionOption.ResponseContentRead, stop.Token).ConfigureAwait(false);
            body = await got.Content.ReadAsByteArrayAsync(stop.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException e) when (!cancel.IsCancellationRequested)
        {
            throw new NoAnswerException($"No answer from the Darts API within {_options.Timeout.TotalSeconds.ToString(CultureInfo.InvariantCulture)} seconds.", e);
        }
        catch (Exception e) when (e is HttpRequestException or IOException)
        {
            throw new NoAnswerException($"Could not reach the Darts API: {e.Message}", e);
        }
        using (got)
        {
            _limits = new Limits(got.Headers);
            JsonElement? whole = null;
            try
            {
                using var read = JsonDocument.Parse(body);
                whole = read.RootElement.Clone();
            }
            catch (JsonException)
            {
                // Dealt with below: an answer that is not JSON is an error whatever its status.
            }
            if (!got.IsSuccessStatusCode)
            {
                throw ApiException.From(got, whole);
            }
            if (whole is not { ValueKind: JsonValueKind.Object } answer || !answer.TryGetProperty("data", out var data))
            {
                throw new ApiException($"The API sent an answer this client could not read (HTTP {(int)got.StatusCode}).", (int)got.StatusCode, "bad_answer");
            }
            return new Answer(this, path, parameters, data, new Row(answer).Part("meta"), got.Headers);
        }
    }

    /// <summary>How long to wait before another try, or null. There is none for spent calls, a bad request or a missing plan.</summary>
    private TimeSpan? WaitAfter(DartsApiException e, int attempt)
    {
        if (attempt >= _options.MaxRetries || e is AllowanceUsedException || e is not (RateLimitException or ServerException or NoAnswerException))
        {
            return null;
        }
        if (e is ApiException { RetryAfter: { } asked })
        {
            return asked <= _options.MaxRetryDelay ? asked : null;
        }
        var wait = TimeSpan.FromMilliseconds(500 * Math.Pow(2, attempt) * (1 + Random.Shared.NextDouble() / 4));
        return wait <= _options.MaxRetryDelay ? wait : _options.MaxRetryDelay;
    }

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex Braces();
}

/// <summary>A day in a parameter. Text such as <c>2026-01-31</c>, a <see cref="DateOnly"/> and a <see cref="DateTime"/> all turn into one by themselves.</summary>
public readonly struct Day
{
    private readonly string? _text;

    /// <summary>A day as the API writes it, such as 2026-01-31.</summary>
    public Day(string text) => _text = text;

    /// <summary>A day of the calendar.</summary>
    public Day(DateOnly day) => _text = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>The day of a moment, in the time zone it is given in.</summary>
    public Day(DateTime moment) : this(DateOnly.FromDateTime(moment)) { }

    /// <summary>From text such as 2026-01-31.</summary>
    public static implicit operator Day(string text) => new(text);

    /// <summary>From a day of the calendar.</summary>
    public static implicit operator Day(DateOnly day) => new(day);

    /// <summary>From a moment.</summary>
    public static implicit operator Day(DateTime moment) => new(moment);

    /// <summary>As the API reads it.</summary>
    public override string ToString() => _text ?? "";
}

/// <summary>What an answer said about your limits. A figure the API did not give is null.</summary>
public sealed class Limits
{
    internal Limits(HttpResponseHeaders? headers)
    {
        int? Read(string name) => headers is not null && headers.TryGetValues(name, out var v) && int.TryParse(v.FirstOrDefault(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : null;
        PerMinute = Read("x-ratelimit-limit");
        Remaining = Read("x-ratelimit-remaining");
        Reset = Read("x-ratelimit-reset");
        Allowance = Read("x-allowance-limit");
        AllowanceRemaining = Read("x-allowance-remaining");
        AllowanceReset = Read("x-allowance-reset");
    }

    /// <summary>Calls a minute on your plan.</summary>
    public int? PerMinute { get; }

    /// <summary>Calls left this minute.</summary>
    public int? Remaining { get; }

    /// <summary>When the minute starts again, as the API sent it.</summary>
    public int? Reset { get; }

    /// <summary>Calls a day on a free key, or a month on a plan.</summary>
    public int? Allowance { get; }

    /// <summary>Calls left of those.</summary>
    public int? AllowanceRemaining { get; }

    /// <summary>When they start again, as the API sent it.</summary>
    public int? AllowanceReset { get; }

    /// <summary>All of them in one line.</summary>
    public override string ToString() => $"PerMinute {PerMinute?.ToString() ?? "unknown"}, Remaining {Remaining?.ToString() ?? "unknown"}, Reset {Reset?.ToString() ?? "unknown"}, Allowance {Allowance?.ToString() ?? "unknown"}, AllowanceRemaining {AllowanceRemaining?.ToString() ?? "unknown"}, AllowanceReset {AllowanceReset?.ToString() ?? "unknown"}";
}
