namespace GrpcGreeter.HostedServices;

/// <summary>サーバーと取り出し側で共有する、キューの保存先</summary>
public static class QueuePath
{
	/// <summary>設定がないときは、一時フォルダーの下を使う。どちらのアプリも同じ場所になる。</summary>
	public static string Resolve(string? configured) =>
		string.IsNullOrEmpty(configured)
			? Path.Combine(Path.GetTempPath(), "grpc-data-ingestion", "queue_a")
			: Path.GetFullPath(configured);
}
