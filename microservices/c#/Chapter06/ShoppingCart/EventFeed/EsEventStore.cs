namespace ShoppingCart.EventFeed
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Text.Json;
  using System.Threading.Tasks;
  using KurrentDB.Client;
  using Microsoft.Extensions.Configuration;

  /// <summary>
  /// イベント専用のデータベースKurrentDB（旧EventStoreDB）を使う実装。
  /// 既定ではSqlEventStoreを使う。設定のEventStoreをKurrentDBにすると、こちらを使う。
  /// </summary>
  public class EsEventStore : IEventStore, IAsyncDisposable
  {
    private const string StreamName = "ShoppingCart";

    // クライアントは接続を使い回すため、シングルトンで登録する。
    private readonly KurrentDBClient client;

    public EsEventStore(IConfiguration configuration) =>
      this.client = new KurrentDBClient(KurrentDBClientSettings.Create(
        configuration.GetConnectionString("KurrentDB") ?? "kurrentdb://localhost:2113?tls=false"));

    public async Task<IEnumerable<Event>> GetEvents(long firstEventSequenceNumber, long lastEventSequenceNumber)
    {
      if (lastEventSequenceNumber < firstEventSequenceNumber)
        return Enumerable.Empty<Event>();

      var result = this.client.ReadStreamAsync(
        Direction.Forwards,
        StreamName,
        StreamPosition.FromInt64(firstEventSequenceNumber));
      if (await result.ReadState == ReadState.StreamNotFound)
        return Enumerable.Empty<Event>();

      var events = new List<Event>();
      await foreach (var e in result)
      {
        var sequenceNumber = e.Event.EventNumber.ToInt64();
        if (sequenceNumber > lastEventSequenceNumber)
          break;
        var metadata = JsonSerializer.Deserialize<EventMetadata>(e.Event.Metadata.Span)!;
        events.Add(new Event(
          sequenceNumber,
          metadata.OccuredAt,
          metadata.EventName,
          JsonSerializer.Deserialize<JsonElement>(e.Event.Data.Span)));
      }
      return events;
    }

    public async Task Raise(string eventName, object content) =>
      await this.client.AppendToStreamAsync(
        StreamName,
        StreamState.Any,
        new[]
        {
          new EventData(
            Uuid.NewUuid(),
            "ShoppingCartEvent",
            JsonSerializer.SerializeToUtf8Bytes(content),
            JsonSerializer.SerializeToUtf8Bytes(new EventMetadata(DateTimeOffset.UtcNow, eventName)))
        });

    public ValueTask DisposeAsync() => this.client.DisposeAsync();

    public record EventMetadata(DateTimeOffset OccuredAt, string EventName);
  }
}
