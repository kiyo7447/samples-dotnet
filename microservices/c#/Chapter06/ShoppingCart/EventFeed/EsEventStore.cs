namespace ShoppingCart.EventFeed
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Text.Json;
  using System.Threading.Tasks;
  using KurrentDB.Client;

  /// <summary>
  /// イベント専用のデータベースKurrentDB（旧EventStoreDB）を使う実装。
  /// 既定ではSqlEventStoreを使う。設定のEventStoreをKurrentDBにすると、こちらを使う。
  /// 書き込みは、KurrentDbEventPublisherが行う。
  /// </summary>
  public class EsEventStore : IEventStore
  {
    public const string StreamName = "ShoppingCart";

    private readonly KurrentDBClient client;

    public EsEventStore(KurrentDBClient client) => this.client = client;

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

    /// <param name="OutboxId">SQL ServerのEventStoreテーブルのID。どこまで送ったかを調べるために使う。</param>
    public record EventMetadata(DateTimeOffset OccuredAt, string EventName, long OutboxId = 0);
  }
}
