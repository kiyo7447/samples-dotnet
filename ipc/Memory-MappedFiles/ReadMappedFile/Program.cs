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

    var data = new byte[accessor.ReadInt32(0)];
    accessor.ReadArray(sizeof(int), data, 0, data.Length);
    Console.WriteLine(Encoding.UTF8.GetString(data));
    return 0;
}
catch (FileNotFoundException)
{
    Console.Error.WriteLine("共有メモリーがありません。先にWriteMappedFileを起動してください。");
    return 1;
}
