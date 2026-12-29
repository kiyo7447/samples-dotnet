using System.IO.MemoryMappedFiles;
using System.Text;

// 名前付きのメモリマップトファイルは、Windowsだけで使える。
if (!OperatingSystem.IsWindows())
{
    Console.Error.WriteLine("このサンプルはWindowsで実行してください。");
    return 1;
}

const string mapName = "testmap";
const int capacity = 10_000;

using var mmf = MemoryMappedFile.CreateNew(mapName, capacity);

using (var accessor = mmf.CreateViewAccessor())
{
    // 先頭の4バイトに長さ、その後ろに本文を書く。
    // 読み取り側が書きかけの本文を読まないように、長さは最後に書く（それまでは0のまま）。
    var data = Encoding.UTF8.GetBytes("Hello, world! 共有メモリーからこんにちは。");
    accessor.WriteArray(sizeof(int), data, 0, data.Length);
    Thread.MemoryBarrier();
    accessor.Write(0, data.Length);
}

// メモリマップトファイルを破棄すると読めなくなるため、読み取りが終わるまで待つ。
Console.WriteLine("書き込みました。ReadMappedFileを実行した後、Enterキーで終了します。");
Console.ReadLine();
return 0;
