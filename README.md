# Ganakix (C# / .NET)

A thin client for the Ganakix astrology API: one method per route. It builds
for .NET 8, with no packages, and for .NET Standard 2.0 (.NET Framework 4.6.1+,
Unity, older Xamarin), with System.Text.Json; see [PACKAGES.md](PACKAGES.md).

> Preview release, version 0.1.0.

## Install

From NuGet ([Ganakix](https://www.nuget.org/packages/Ganakix)):

```sh
dotnet add package Ganakix
```

Or from GitHub:

```sh
git clone https://github.com/ganakix/ganakix-csharp
dotnet add reference ganakix-csharp/src/Ganakix/Ganakix.csproj
```

## Quickstart

```csharp
using Ganakix;

var ganakix = new GanakixClient(Environment.GetEnvironmentVariable("GANAKIX_API_KEY")!);
try
{
    var reply = await ganakix.PanchangaAsync(new Dictionary<string, object>
    {
        ["datetime_utc"] = "2024-06-15T04:00:00Z",
        ["latitude"] = 51.5074,
        ["longitude"] = -0.1278,
        ["timezone"] = "Europe/London",
    });
    Console.WriteLine(reply.GetProperty("data"));
}
catch (GanakixException e)
{
    Console.WriteLine($"{e.Status} {e.Code} {e.RequestId}");
}
```

POST routes take the request body (any object that serialises to JSON); GET
routes take their path and query parameters as arguments. Every method takes
`requestId` and a `CancellationToken`, and returns the reply as a
`JsonElement`. Pass your own `HttpClient` for tests, proxies or timeouts.

## Live smoke test

One live `/birth-chart` call with a made-up chart, to check a key and a server. It needs `GANAKIX_API_KEY`; `GANAKIX_BASE_URL` is optional (the default is `https://api.ganakix.com/v1`). It prints the request id and exits 0 on success, 1 on an error reply, 2 without a key. It never prints the key.

```sh
GANAKIX_API_KEY=... dotnet run --project smoke/Ganakix.Smoke
```

## Develop

```sh
dotnet run --project tests/Ganakix.Tests                                 # .NET 8 build
dotnet run --project tests/Ganakix.Tests -p:GanakixTfm=netstandard2.0   # .NET Standard 2.0 build
```
