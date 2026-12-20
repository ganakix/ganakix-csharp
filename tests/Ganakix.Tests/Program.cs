// The client against a mock handler: no network, no key. `dotnet run --project tests/Ganakix.Tests`.
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Ganakix;

const string Key = "test-key-not-real";
var failures = 0;
void Check(bool ok, string what)
{
    if (!ok) { failures++; Console.WriteLine("FAIL: " + what); }
}

// Posts JSON with the key and returns the envelope.
var mock = new Mock(200, "{\"success\":true,\"version\":\"1\",\"request_id\":\"r\",\"timestamp\":\"t\",\"data\":{\"tithi\":\"made-up\"}}");
var c = new GanakixClient(Key, "https://mock.invalid/v1/", new HttpClient(mock));
var reply = await c.PanchangaAsync(new Dictionary<string, object> { ["datetime_utc"] = "2000-01-01T00:00:00Z" }, "abc");
Check(reply.GetProperty("success").GetBoolean(), "envelope");
Check(mock.Seen[0].Url == "https://mock.invalid/v1/panchanga", "url " + mock.Seen[0].Url);
Check(mock.Seen[0].Method == "POST", "method");
Check(mock.Seen[0].Auth == "Bearer " + Key, "auth");
Check(mock.Seen[0].RequestId == "abc", "request id");
Check(mock.Seen[0].Body == "{\"datetime_utc\":\"2000-01-01T00:00:00Z\"}", "body " + mock.Seen[0].Body);

// Fills path parameters and leaves out unset query values.
mock = new Mock(200, "{\"success\":true}");
c = new GanakixClient(Key, "https://mock.invalid/v1", new HttpClient(mock));
await c.TarotCardsCardIdAsync("major 00/fool");
await c.LocationSearchAsync("made-up town", limit: 3);
Check(mock.Seen[0].Url == "https://mock.invalid/v1/tarot/cards/major%2000%2Ffool", "path " + mock.Seen[0].Url);
Check(mock.Seen[0].Body == null, "no body on GET");
Check(mock.Seen[1].Url == "https://mock.invalid/v1/location/search?q=made-up%20town&limit=3", "query " + mock.Seen[1].Url);

// Throws with the API's code and the request id.
mock = new Mock(422, "{\"error\":{\"code\":\"INVALID_DATE\",\"message\":\"bad date\"}}");
c = new GanakixClient(Key, httpClient: new HttpClient(mock));
try
{
    await c.BirthChartAsync(new Dictionary<string, object>());
    Check(false, "should throw");
}
catch (GanakixException e)
{
    Check(e.Status == 422 && e.Code == "INVALID_DATE" && e.RequestId == "req-1", "error fields");
    Check(!e.Message.Contains(Key) && !c.ToString().Contains(Key), "key never shown");
}
Check(mock.Seen[0].Url.StartsWith("https://api.ganakix.com/v1/birth-chart"), "default base");

// Needs a key.
try { _ = new GanakixClient(""); Check(false, "empty key accepted"); } catch (ArgumentException) { }

Console.WriteLine(failures == 0 ? "client_test: all checks passed" : $"client_test: {failures} failed");
return failures == 0 ? 0 : 1;

sealed record Seen(string Method, string Url, string? Auth, string? RequestId, string? Body);

sealed class Mock : HttpMessageHandler
{
    private readonly int _status;
    private readonly string _reply;
    public List<Seen> Seen { get; } = new();
    public Mock(int status, string reply) { _status = status; _reply = reply; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.TryGetValues("Authorization", out var auth);
        request.Headers.TryGetValues("x-request-id", out var rid);
        var body = request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        Seen.Add(new Seen(request.Method.Method, request.RequestUri!.AbsoluteUri, auth == null ? null : string.Join(",", auth), rid == null ? null : string.Join(",", rid), body));
        var res = new HttpResponseMessage((HttpStatusCode)_status) { Content = new StringContent(_reply, Encoding.UTF8, "application/json") };
        res.Headers.TryAddWithoutValidation("x-request-id", "req-1");
        return res;
    }
}
