namespace ShoppingCart.EventFeed
{
  using System;
  using System.Collections.Generic;
  using System.Linq;

  public interface IEventStore
  {
    IEnumerable<Event> GetEvents(long firstEventSequenceNumber, long lastEventSequenceNumber);
    void Raise(string eventName, object content);
  }
  
  public class EventStore : IEventStore
  {
    private static long currentSequenceNumber = 0;
    private static readonly List<Event> Database = new();
    // 採番と登録を同じロックの中で行う。別々に行うと、後の番号が先に見え、読み手が前の番号を読み飛ばす。
    private static readonly object Gate = new();

    public IEnumerable<Event> GetEvents(
      long firstEventSequenceNumber,
      long lastEventSequenceNumber) 
    {
      lock (Gate)
        return Database
          .Where(e =>
            e.SequenceNumber >= firstEventSequenceNumber &&
            e.SequenceNumber <= lastEventSequenceNumber)
          .ToList();
    }

    public void Raise(string eventName, object content)
    {
      lock (Gate)
        Database.Add(
          new Event(
            ++currentSequenceNumber,
            DateTimeOffset.UtcNow,
            eventName,
            content));
    }
  }
}