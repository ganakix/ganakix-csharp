#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Ganakix;

/// <summary>
/// The Ganakix API client: one method per route (see Operations.cs). The call
/// behind every method puts the key in the Authorization header, sends and
/// reads JSON, and throws <see cref="GanakixException"/> for any reply that is
/// not a success. No retry, no cache. On .NET 8 it needs no package; on
/// .NET Standard 2.0 it needs System.Text.Json.
/// Pass your own HttpClient for tests, proxies or timeouts.
/// </summary>
public partial class GanakixClient
{
    public const string DefaultBaseUrl = "https://api.ganakix.com/v1";
    public const string Version = "0.1.0";

    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly HttpClient _http;

    public GanakixClient(string apiKey, string baseUrl = DefaultBaseUrl, HttpClient? httpClient = null)
    {
        if (string.IsNullOrEmpty(apiKey)) throw new ArgumentException("apiKey is required", nameof(apiKey));
        _apiKey = apiKey;
        _baseUrl = baseUrl;
        _http = httpClient ?? new HttpClient();
    }

    /// <summary>Never shows the key.</summary>
    public override string ToString() => $"GanakixClient({_baseUrl})";

    public static string BuildUrl(string baseUrl, string path, IReadOnlyDictionary<string, string>? pathParams = null, IReadOnlyDictionary<string, object?>? query = null)
    {
        var filled = Regex.Replace(path, @"\{(\w+)\}", m =>
        {
            if (pathParams == null || !pathParams.TryGetValue(m.Groups[1].Value, out var v) || string.IsNullOrEmpty(v))
                throw new ArgumentException($"missing path parameter {m.Groups[1].Value}");
            return Uri.EscapeDataString(v);
        });
        var pairs = (query ?? new Dictionary<string, object?>())
            .Where(kv => kv.Value != null)
            .Select(kv => Uri.EscapeDataString(kv.Key) + "=" + Uri.EscapeDataString(kv.Value is bool b ? (b ? "true" : "false") : Convert.ToString(kv.Value, System.Globalization.CultureInfo.InvariantCulture)!))
            .ToList();
        return baseUrl.TrimEnd('/') + filled + (pairs.Count > 0 ? "?" + string.Join("&", pairs) : "");
    }

    private async Task<JsonElement> CallAsync(string method, string path, IReadOnlyDictionary<string, string>? pathParams,
        IReadOnlyDictionary<string, object?>? query, object? body, string? requestId, CancellationToken cancellationToken)
    {
        using var req = new HttpRequestMessage(new HttpMethod(method), BuildUrl(_baseUrl, path, pathParams, query));
        req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _apiKey);
        req.Headers.TryAddWithoutValidation("Accept", "application/json");
        req.Headers.TryAddWithoutValidation("User-Agent", "ganakix-csharp/" + Version);
        if (!string.IsNullOrEmpty(requestId)) req.Headers.TryAddWithoutValidation("x-request-id", requestId);
        if (body != null) req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        using var res = await _http.SendAsync(req, cancellationToken).ConfigureAwait(false);
#if NETSTANDARD2_0
        var text = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
#else
        var text = await res.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#endif
        JsonElement parsed = default;
        var isJson = false;
        if (text.Length > 0)
        {
            try
            {
                using var doc = JsonDocument.Parse(text);
                parsed = doc.RootElement.Clone();
                isJson = true;
            }
            catch (JsonException)
            {
            }
        }
        var status = (int)res.StatusCode;
        if (status < 200 || status > 299)
        {
            res.Headers.TryGetValues("x-request-id", out var ids);
            throw new GanakixException(status, isJson ? parsed : null, text, ids?.FirstOrDefault());
        }
        return parsed;
    }
}

/// <summary>A reply that is not a success: the HTTP status, and the API's error code and message when it sent them.</summary>
public sealed class GanakixException : Exception
{
    public int Status { get; }
    public string? Code { get; }
    public string? RequestId { get; }
    public JsonElement? Body { get; }
    public string RawBody { get; }

    public GanakixException(int status, JsonElement? body, string rawBody, string? requestId)
        : base(Describe(status, body))
    {
        Status = status;
        Body = body;
        RawBody = rawBody;
        RequestId = requestId;
        Code = ErrorField(body, "code");
    }

    private static string? ErrorField(JsonElement? body, string name) =>
        body is { ValueKind: JsonValueKind.Object } b && b.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.Object
            && e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static string Describe(int status, JsonElement? body)
    {
        var code = ErrorField(body, "code");
        var message = ErrorField(body, "message");
        return $"{status}{(code == null ? "" : " " + code)}{(message == null ? "" : ": " + message)}";
    }
}
