using Microsoft.AspNetCore.ResponseCompression;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// 動的に作るHTMLを圧縮する。静的ファイルは、MapStaticAssetsが発行時に圧縮したものを配信する。
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseRouting();
app.UseAuthorization();

// ビルド時にファイル名へハッシュを付け、長期間のキャッシュとETagを有効にする。
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
