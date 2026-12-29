using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;

// MinIOなど、S3互換のサーバーに接続する。接続情報は環境変数で変更できる。
var serviceUrl = Environment.GetEnvironmentVariable("S3_SERVICE_URL") ?? "http://127.0.0.1:9000/";
var accessKey = Environment.GetEnvironmentVariable("S3_ACCESS_KEY") ?? "minioadmin";
var secretKey = Environment.GetEnvironmentVariable("S3_SECRET_KEY") ?? "minioadmin";

using var client = new AmazonS3Client(accessKey, secretKey, new AmazonS3Config
{
    ServiceURL = serviceUrl,
    // MinIOを動かすときはこれが必要
    ForcePathStyle = true,
});

const string bucketName = "bucket03";
// ほかのファイルを上書きしないように、サンプル専用のフォルダーに置く。
const string key = "samples-dotnet/TextFile.txt";

// バケットを作成する
if (await AmazonS3Util.DoesS3BucketExistV2Async(client, bucketName))
{
    Console.WriteLine($"既にバケットはある。BucketName={bucketName}");
}
else
{
    await client.PutBucketAsync(new PutBucketRequest { BucketName = bucketName });
    Console.WriteLine($"バケットを作成した。BucketName={bucketName}");
}

// バケットの一覧を表示する
var buckets = await client.ListBucketsAsync();
foreach (var bucket in buckets.Buckets ?? [])
{
    Console.WriteLine(bucket.BucketName);
}

// ファイルをアップロードする。二度目は更新される。
await client.PutObjectAsync(new PutObjectRequest
{
    BucketName = bucketName,
    Key = key,
    FilePath = Path.Combine(AppContext.BaseDirectory, "TextFile.txt"),
});
Console.WriteLine($"ファイルのアップロードは成功した。BucketName={bucketName}, Key={key}");

// ファイルをダウンロードする
using var response = await client.GetObjectAsync(bucketName, key);
using var reader = new StreamReader(response.ResponseStream);
Console.WriteLine("ファイルのダウンロードに成功した。");
Console.WriteLine(await reader.ReadToEndAsync());
