using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

var config = new ConfigurationBuilder().AddUserSecrets<Program>().AddEnvironmentVariables().Build();
string? key = config["WEATHERAPI_KEY"];

if (string.IsNullOrWhiteSpace(key))
{
    Console.WriteLine("Задайте WEATHERAPI_KEY в User Secrets.");
    return 1;
}

using var client = new HttpClient();
client.BaseAddress = new Uri("https://api.weatherapi.com/v1/");
string url = "current.json?key=" + Uri.EscapeDataString(key);

try
{
    using var get = await client.GetAsync(url + "&q=Moscow");
    bool getOk = await CheckResponse(get, false);

    var cities = new { locations = new[] { new { q = "Moscow" }, new { q = "Kazan" } } };
    using var post = await client.PostAsJsonAsync(url + "&q=bulk", cities);
    bool postOk = await CheckResponse(post, true);
    return getOk && postOk ? 0 : 1;
}
catch (HttpRequestException)
{
    Console.WriteLine("Не удалось подключиться к WeatherAPI.");
}
catch (TaskCanceledException)
{
    Console.WriteLine("Время ожидания ответа истекло.");
}
return 1;

static async Task<bool> CheckResponse(HttpResponseMessage response, bool bulk)
{
    Console.WriteLine(bulk ? "POST /current.json (Москва и Казань)" : "GET /current.json (Москва)");
    Console.WriteLine($"Статус: {(int)response.StatusCode} {response.StatusCode}");
    string? type = response.Content.Headers.ContentType?.MediaType;
    Console.WriteLine($"Content-Type: {response.Content.Headers.ContentType}");
    Console.WriteLine($"Date: {response.Headers.Date}");
    string body = await response.Content.ReadAsStringAsync();
    Console.WriteLine(body);

    using var json = JsonDocument.Parse(body);
    var root = json.RootElement;
    bool ok;
    if (bulk)
    {
        ok = root.TryGetProperty("bulk", out var items) && items.ValueKind == JsonValueKind.Array
            && items.GetArrayLength() == 2
            && items.EnumerateArray().All(item => item.TryGetProperty("query", out var query)
                && HasWeather(query));
    }
    else
        ok = HasWeather(root);

    Console.WriteLine(ok ? "[OK] Получены город и температура." : "[FAIL] Нет данных о погоде.");
    return ok;
}

static bool HasWeather(JsonElement data)
{
    return data.TryGetProperty("location", out var location)
        && location.TryGetProperty("name", out var name) && name.ValueKind == JsonValueKind.String
        && data.TryGetProperty("current", out var current)
        && current.TryGetProperty("temp_c", out var temp) && temp.ValueKind == JsonValueKind.Number;
}
