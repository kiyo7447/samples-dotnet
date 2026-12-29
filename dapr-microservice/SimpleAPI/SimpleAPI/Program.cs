string[] summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/hi", () => $"Hello .NET {Environment.Version}");

// メソッドを直接渡す書き方と、ラムダ式の中で呼び出す書き方。結果は同じ。
app.MapGet("/weather", GetForecasts);
app.MapGet("/weather2", () => GetForecasts());

app.Run();

WeatherForecast[] GetForecasts() =>
	Enumerable.Range(1, 5)
		.Select(index => new WeatherForecast(
			DateOnly.FromDateTime(DateTime.Now).AddDays(index),
			Random.Shared.Next(-20, 55),
			summaries[Random.Shared.Next(summaries.Length)]))
		.ToArray();

record WeatherForecast(DateOnly Date, int TemperatureC, string Summary)
{
	public int TemperatureF => 32 + (int)(TemperatureC * 9 / 5.0);
}
