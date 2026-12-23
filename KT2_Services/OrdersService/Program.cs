using System.Net;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);
var usersUrl = builder.Configuration["UsersServiceUrl"] ?? "http://localhost:5001";
builder.Services.AddHttpClient<UserApiClient>(client =>
{
    client.BaseAddress = new Uri(usersUrl);
    client.Timeout = TimeSpan.FromSeconds(2);
});
builder.Services.AddSingleton<OrderStore>();

var app = builder.Build();

app.MapGet("/orders/{id:int}", (int id, OrderStore store) =>
{
    var order = store.Get(id);
    return order is null ? Results.NotFound() : Results.Ok(order);
});

app.MapPost("/orders", async (CreateOrder request, UserApiClient users, OrderStore store) =>
{
    try
    {
        var user = await users.GetUser(request.UserId);
        if (user is null)
            return Results.BadRequest(new { message = "Пользователь не найден" });

        var order = store.Create(request.UserId, request.Product, request.Price);
        return Results.Created($"/orders/{order.Id}", new { order, user });
    }
    catch (TaskCanceledException)
    {
        return Results.Json(new { message = "Сервис пользователей отвечает слишком долго" }, statusCode: 504);
    }
    catch (HttpRequestException)
    {
        return Results.Json(new { message = "Сервис пользователей недоступен" }, statusCode: 503);
    }
});

app.Run();

public sealed class UserApiClient(HttpClient client)
{
    public async Task<UserDto?> GetUser(int id)
    {
        var response = await client.GetAsync($"/users/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>();
    }
}

public sealed class OrderStore
{
    private readonly List<Order> orders = [];

    public Order Create(int userId, string product, decimal price)
    {
        var order = new Order(orders.Count + 1, userId, product, price);
        orders.Add(order);
        return order;
    }

    public Order? Get(int id) => orders.FirstOrDefault(x => x.Id == id);
}

public record UserDto(int Id, string Name, string Email);
public record Order(int Id, int UserId, string Product, decimal Price);
public record CreateOrder(int UserId, string Product, decimal Price);
