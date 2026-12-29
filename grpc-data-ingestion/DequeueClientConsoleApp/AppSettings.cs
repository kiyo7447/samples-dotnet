namespace DequeueClientConsoleApp;

public class AppSettings
{
	/// <summary>取り出しの間隔（秒）</summary>
	public int DoWorkTimeSpan { get; set; } = 3;

	/// <summary>ほかのプロセスがキューを使い終わるまで待つ時間（秒）</summary>
	public int QueueAccessTimeout { get; set; } = 30;

	/// <summary>キューの保存先。空のときは、サーバーと同じ既定の場所を使う。</summary>
	public string QueuePath { get; set; } = "";
}
