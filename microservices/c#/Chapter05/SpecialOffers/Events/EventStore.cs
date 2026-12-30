namespace SpecialOffers.Events
{
  using System;
  using System.Collections.Generic;
  using System.Linq;

  public interface IEventStore
  {
    void RaiseEvent(string name, object content);
    IEnumerable<EventFeedEvent> GetEvents(int start, int end);
  }

  public class EventStore : IEventStore
  {
    private static long currentSequenceNumber = 0; 
    private static readonly List<EventFeedEvent> Database = new();
    // 採番と登録を同じロックの中で行う。別々に行うと、後の番号が先に見え、読み手が前の番号を読み飛ばす。
    private static readonly object Gate = new();

    public void RaiseEvent(string name, object content)
    {
      lock (Gate)
        Database.Add(new EventFeedEvent(++currentSequenceNumber, DateTimeOffset.UtcNow, name, content));
    }

    public IEnumerable<EventFeedEvent> GetEvents(int start, int end)
    {
      lock (Gate)
        return Database
          .Where(e => start <= e.SequenceNumber && e.SequenceNumber < end)
          .ToList();
    }
  }

  public record EventFeedEvent(long SequenceNumber, DateTimeOffset OccuredAt, string Name, object Content);
}