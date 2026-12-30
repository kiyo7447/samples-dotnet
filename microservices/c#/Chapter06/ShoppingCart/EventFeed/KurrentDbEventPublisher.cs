namespace ShoppingCart.EventFeed
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Text;
  using System.Text.Json;
  using System.Threading;
  using System.Threading.Tasks;
  using Dapper;
  using KurrentDB.Client;
  using Microsoft.Data.SqlClient;
  using Microsoft.Extensions.Configuration;
  using Microsoft.Extensions.Hosting;
  using Microsoft.Extensions.Logging;

  /// <summary>
  /// カートと一緒にSQL Serverへ記録したイベントを、番号の順にKurrentDBへ送る。
  /// KurrentDBが停止していても、イベントはSQL Serverに残り、復旧した後に送られる。
  /// </summary>
  public class KurrentDbEventPublisher : BackgroundService
  {
    private readonly KurrentDBClient client;
    private readonly string connectionString;
    private readonly ILogger<KurrentDbEventPublisher> logger;

    public KurrentDbEventPublisher(
      KurrentDBClient client, IConfiguration configuration, ILogger<KurrentDbEventPublisher> logger)
    {
      this.client = client;
      this.connectionString = configuration.GetConnectionString("ShoppingCart") is { Length: > 0 } value
        ? value
        : throw new InvalidOperationException("ConnectionStrings:ShoppingCart を設定してください。");
      this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
      while (!stoppingToken.IsCancellationRequested)
      {
        var wait = TimeSpan.FromSeconds(1);
        try
        {
          if (await PublishNext(stoppingToken) > 0)
            continue;
        }
        catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
        {
          this.logger.LogError(ex, "KurrentDBへの送信に失敗しました。後で再試行します。");
          wait = TimeSpan.FromSeconds(5);
        }

        try
        {
          await Task.Delay(wait, stoppingToken);
        }
        catch (OperationCanceledException)
        {
          // 停止の要求
        }
      }
    }

    private const string ReadUnpublishedSql =
      @"select top (100) ID, OccurredAt, Name, Content from EventStore where ID > @LastId order by ID";

    private async Task<int> PublishNext(CancellationToken cancellationToken)
    {
      // 送った位置は、KurrentDBの最後のイベントから調べる。別に保存すると、保存の前に停止したときに二重に送る。
      var (lastId, expectedState) = await GetLastPublished(cancellationToken);

      await using var conn = new SqlConnection(this.connectionString);
      var rows = (await conn.QueryAsync<OutboxRow>(new CommandDefinition(
        ReadUnpublishedSql, new { LastId = lastId }, cancellationToken: cancellationToken))).ToList();
      if (rows.Count == 0)
        return 0;

      // 調べた後にほかの処理が書き込んでいたら、失敗する。次の回に、位置を調べ直してから送る。
      await this.client.AppendToStreamAsync(
        EsEventStore.StreamName,
        expectedState,
        rows.Select(row => new EventData(
          Uuid.NewUuid(),
          "ShoppingCartEvent",
          Encoding.UTF8.GetBytes(row.Content),
          JsonSerializer.SerializeToUtf8Bytes(new EsEventStore.EventMetadata(row.OccurredAt, row.Name, row.ID)))),
        cancellationToken: cancellationToken);
      return rows.Count;
    }

    private async Task<(long LastId, StreamState ExpectedState)> GetLastPublished(CancellationToken cancellationToken)
    {
      var result = this.client.ReadStreamAsync(
        Direction.Backwards, EsEventStore.StreamName, StreamPosition.End, maxCount: 1, cancellationToken: cancellationToken);
      if (await result.ReadState == ReadState.StreamNotFound)
        return (0, StreamState.NoStream);

      await foreach (var e in result)
      {
        var metadata = JsonSerializer.Deserialize<EsEventStore.EventMetadata>(e.Event.Metadata.Span)!;
        return (metadata.OutboxId, StreamState.StreamRevision(e.Event.EventNumber.ToUInt64()));
      }
      return (0, StreamState.NoStream);
    }

    private record OutboxRow(int ID, DateTimeOffset OccurredAt, string Name, string Content);
  }
}
