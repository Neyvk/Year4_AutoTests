using System.Diagnostics;
using System.Net;
using System.Text;

await SuccessTest();
await UnavailableServiceTest();
await ResponseTimeTest();
Console.WriteLine("Все интеграционные тесты КТ-2 пройдены.");

static async Task SuccessTest()
{
    var client = CreateClient(async request =>
    {
        await Task.Yield();
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"id\":1,\"name\":\"Иван\",\"email\":\"ivan@example.com\"}", Encoding.UTF8, "application/json")
        };
    });

    var user = await new UserApiClient(client).GetUser(1);
    Check(user?.Name == "Иван", "сервис заказов получил данные пользователя");
}

static async Task UnavailableServiceTest()
{
    var client = CreateClient(_ => throw new HttpRequestException("Сервис выключен"));
    try
    {
        await new UserApiClient(client).GetUser(1);
        throw new Exception("Ожидалась ошибка соединения");
    }
    catch (HttpRequestException)
    {
        Console.WriteLine("[OK] ошибка недоступного сервиса обработана");
    }
}

static async Task ResponseTimeTest()
{
    var client = CreateClient(async _ =>
    {
        await Task.Delay(30);
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"id\":2,\"name\":\"Анна\",\"email\":\"anna@example.com\"}", Encoding.UTF8, "application/json")
        };
    });
    var timer = Stopwatch.StartNew();
    await new UserApiClient(client).GetUser(2);
    timer.Stop();
    Check(timer.ElapsedMilliseconds < 500, $"время ответа меньше 500 мс ({timer.ElapsedMilliseconds} мс)");
}

static HttpClient CreateClient(Func<HttpRequestMessage, Task<HttpResponseMessage>> action) =>
    new(new TestHandler(action)) { BaseAddress = new Uri("http://users.test") };

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception($"Тест не пройден: {name}");
    Console.WriteLine($"[OK] {name}");
}

sealed class TestHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> action) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => action(request);
}
