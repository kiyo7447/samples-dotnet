using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Dapr.Client;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Daprのサイドカーを通して、simplebackendを呼び出すHttpClient
builder.Services.AddKeyedSingleton("simplebackend", (_, _) => DaprClient.CreateInvokeHttpClient("simplebackend"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.MapStaticAssets();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
