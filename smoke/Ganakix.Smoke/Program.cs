// Live smoke test: one /birth-chart call. Needs GANAKIX_API_KEY;
// GANAKIX_BASE_URL is optional. Never prints the key.
//
//   dotnet run --project smoke/Ganakix.Smoke
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Ganakix;

var key = Environment.GetEnvironmentVariable("GANAKIX_API_KEY");
if (string.IsNullOrEmpty(key))
{
    Console.Error.WriteLine("Set GANAKIX_API_KEY (and GANAKIX_BASE_URL for another server).");
    return 2;
}
var baseUrl = Environment.GetEnvironmentVariable("GANAKIX_BASE_URL");
var ganakix = string.IsNullOrEmpty(baseUrl) ? new GanakixClient(key) : new GanakixClient(key, baseUrl);

// A made-up chart, not a real person's birth details.
var chart = new Dictionary<string, object>
{
    ["datetime_utc"] = "1992-08-14T09:30:00Z",
    ["latitude"] = 40.7128,
    ["longitude"] = -74.006,
    ["timezone"] = "America/New_York",
};

try
{
    var reply = await ganakix.BirthChartAsync(chart);
    if (!reply.TryGetProperty("success", out var success) || success.ValueKind != JsonValueKind.True
        || !reply.TryGetProperty("data", out var data) || data.ValueKind == JsonValueKind.Null)
    {
        Console.WriteLine("failed: the reply has no data");
        return 1;
    }
    var fields = data.ValueKind == JsonValueKind.Object ? data.EnumerateObject().Count() : 0;
    Console.WriteLine($"ok: request_id={Field(reply, "request_id")} version={Field(reply, "version")} data fields={fields}");
    return 0;
}
catch (GanakixException e)
{
    Console.WriteLine($"failed: status={e.Status} code={e.Code} request_id={e.RequestId}");
    return 1;
}
catch (Exception e)
{
    Console.WriteLine($"failed: {e.GetType().Name}: {e.Message}");
    return 1;
}

static string Field(JsonElement reply, string name) =>
    reply.TryGetProperty(name, out var value) ? value.ToString() : "";
