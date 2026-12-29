namespace ShoppingCart.EventFeed
{
  using System;
  using System.Collections.Generic;
  using Microsoft.Data.SqlClient;
  using System.Text.Json;
  using System.Threading.Tasks;
  using System.Linq;
  using Dapper;
  using Microsoft.Extensions.Configuration;

  public class SqlEventStore : IEventStore
  {
    private readonly string connectionString;

    public SqlEventStore(IConfiguration configuration) =>
      this.connectionString = configuration.GetConnectionString("ShoppingCart") is { Length: > 0 } value
        ? value
        : throw new InvalidOperationException("ConnectionStrings:ShoppingCart を設定してください。");

    private const string WriteEventSql =
      @"insert into EventStore(Name, OccurredAt, Content) values (@Name, @OccurredAt, @Content)";

    public async Task Raise(string eventName, object content)
    {
      var jsonContent = JsonSerializer.Serialize(content);
      await using var conn = new SqlConnection(this.connectionString);
      await conn.ExecuteAsync(
        WriteEventSql,
        new
        {
          Name = eventName,
          OccurredAt = DateTimeOffset.Now,
          Content = jsonContent
        });
    }

    private const string ReadEventsSql =
      @"select ID, OccurredAt, Name, Content from EventStore where ID >= @Start and ID <= @End order by ID";

    public async Task<IEnumerable<Event>> GetEvents(
      long firstEventSequenceNumber,
      long lastEventSequenceNumber)
    {
      await using var conn = new SqlConnection(this.connectionString);
      var rows = await conn.QueryAsync<EventRow>(
          ReadEventsSql,
          new
          {
            Start = firstEventSequenceNumber,
            End = lastEventSequenceNumber
          });
      return rows.Select(row =>
        new Event(row.ID, row.OccurredAt, row.Name, JsonSerializer.Deserialize<JsonElement>(row.Content)));
    }
    private record EventRow(int ID, DateTimeOffset OccurredAt, string Name, string Content);
  }
}