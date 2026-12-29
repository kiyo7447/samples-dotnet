using System.IO.MemoryMappedFiles;
using System.Text;

if (!OperatingSystem.IsWindows())
{
    Console.Error.WriteLine("このサンプルはWindowsで実行してください。");
    return 1;
}

try
{
    // 既存のメモリマップトファイルを開く
    using var mmf = MemoryMappedFile.OpenExisting("testmap", MemoryMappedFileRights.Read);
    using var accessor = mmf.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read);

    // 長さが書かれるまで、最大5秒待つ。
    int length;
    if (!SpinWait.SpinUntil(() => accessor.ReadInt32(0) != 0, TimeSpan.FromSeconds(5))
        || (length = accessor.ReadInt32(0)) < 0 || length > accessor.Capacity - sizeof(int))
    {
        Console.Error.WriteLine("共有メモリーの内容を読み取れません。WriteMappedFileが作ったものか確認してください。");
        return 1;
    }
    Thread.MemoryBarrier();

    var data = new byte[length];
    accessor.ReadArray(sizeof(int), data, 0, data.Length);
    Console.WriteLine(Encoding.UTF8.GetString(data));
    return 0;
}
catch (FileNotFoundException)
{
    Console.Error.WriteLine("共有メモリーがありません。先にWriteMappedFileを起動してください。");
    return 1;
}
