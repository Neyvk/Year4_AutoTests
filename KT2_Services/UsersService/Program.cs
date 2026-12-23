var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var users = new List<User>
{
    new(1, "Иван Петров", "ivan@example.com"),
    new(2, "Анна Соколова", "anna@example.com")
};

app.MapGet("/users", () => Results.Ok(users));
app.MapGet("/users/{id:int}", (int id) =>
{
    var user = users.FirstOrDefault(x => x.Id == id);
    return user is null ? Results.NotFound() : Results.Ok(user);
});
app.MapPost("/users", (CreateUser request) =>
{
    var user = new User(users.Max(x => x.Id) + 1, request.Name, request.Email);
    users.Add(user);
    return Results.Created($"/users/{user.Id}", user);
});

app.Run();

public record User(int Id, string Name, string Email);
public record CreateUser(string Name, string Email);
