using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

var start = await GetStartIdFromDatastore();
// 1回で最大100件を読む。
var end = start + 100;
var baseUrl = Environment.GetEnvironmentVariable("SPECIAL_OFFERS_URL") ?? "http://special-offers:5002";
using var client = new HttpClient();
client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
using var resp = await client.GetAsync(new Uri($"{baseUrl}/events?start={start}&end={end}"));
resp.EnsureSuccessStatusCode();
await ProcessEvents(await resp.Content.ReadAsStreamAsync());
await SaveStartIdToDataStore(start);

// fake implementation. Should get from a real database
Task<long> GetStartIdFromDatastore() => Task.FromResult(0L);

// fake implementation. Should apply business rules to events
async Task ProcessEvents(Stream content)
{
  var events = await JsonSerializer.DeserializeAsync<SpecialOfferEvent[]>(content, JsonSerializerOptions.Web) ?? [];
  foreach (var @event in events)
  {
    Console.WriteLine(@event);
    start = Math.Max(start, @event.SequenceNumber + 1);
  }
}

Task SaveStartIdToDataStore(long startId) => Task.CompletedTask;

public record SpecialOfferEvent(long SequenceNumber, DateTimeOffset OccuredAt, string Name, object Content);