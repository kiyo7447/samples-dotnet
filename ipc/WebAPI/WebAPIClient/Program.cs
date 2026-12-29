using System.Net.Http.Json;

using var client = new HttpClient { BaseAddress = new Uri(args.FirstOrDefault() ?? "http://localhost:5017") };

// 文字列を取得する
Console.WriteLine(await client.GetStringAsync("/"));

// JSONを取得して、オブジェクトに変換する
var forecasts = await client.GetFromJsonAsync<WeatherForecast[]>("/WeatherForecast") ?? [];
foreach (var forecast in forecasts)
{
    Console.WriteLine($"{forecast.Date}: {forecast.TemperatureC}℃ {forecast.Summary}");
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary);
