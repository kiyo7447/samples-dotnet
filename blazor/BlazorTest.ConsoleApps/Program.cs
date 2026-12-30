using System.Net.Http.Json;
using BlazorTest.Shared;

// 画面と同じ入力チェックをしてから、APIで更新する。
// 使い方: BlazorTest.ConsoleApps [サーバーのURL]
var employee = new Employee { Code = "6", Name = "abe kiyotaka", BirthdayText = "2011/01/17", SalaryText = "3000000" };

if (!employee.Validation())
{
	foreach (var (field, message) in employee.ErrorMessage)
	{
		Console.WriteLine($"field name={field}, error message={message}");
	}
	return 1;
}

using var client = new HttpClient { BaseAddress = new Uri(args.FirstOrDefault() ?? "http://localhost:40297/") };
using var response = await client.PostAsJsonAsync("api/Employees/Update", new List<Employee> { employee });
response.EnsureSuccessStatusCode();

foreach (var updated in await response.Content.ReadFromJsonAsync<List<Employee>>() ?? [])
{
	if (!updated.IsValid())
	{
		Console.Error.WriteLine($"更新できませんでした。{string.Join(", ", updated.ErrorMessage.Values)}");
		return 1;
	}
	Console.WriteLine($"更新しました。Code={updated.Code}, Name={updated.Name}, Age={updated.Age}");
}
return 0;
