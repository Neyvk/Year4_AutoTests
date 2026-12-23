using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Services;
using Microsoft.eShopWeb.ApplicationCore.Specifications;
using Microsoft.eShopWeb.Infrastructure.Data;
using NSubstitute;
using Xunit;

namespace KT5.TopDown;

public class TopDownTests
{
    //Демонстрация верхнего уровня тестирования с использованием заглушек.
    [Fact]
    public async Task Stage1_WithStubs_CheckoutCreatesCorrectOrder()
    {

        var catalog = Substitute.For<IRepository<CatalogItem>>();
        var baskets = Substitute.For<IRepository<Basket>>();
        var orders = Substitute.For<IRepository<Order>>();
        var product = Substitute.For<CatalogItem>(1, 1, "Клавиатура", "Игровая клавиатура", 1200m, "keyboard.png");
        product.Id.Returns(1);
        var basket = new Basket("topdown@example.com");
        basket.AddItem(product.Id, product.Price, 1);
        baskets.FirstOrDefaultAsync(Arg.Any<BasketWithItemsSpecification>(), default).Returns(basket);
        catalog.ListAsync(Arg.Any<CatalogItemsSpecification>(), default).Returns(new List<CatalogItem> { product });

        var service = CreateOrderService(baskets, catalog, orders);
        await service.CreateOrderAsync(basket.Id, TestAddress());

        await orders.Received(1).AddAsync(Arg.Is<Order>(x =>
            x.BuyerId == "topdown@example.com" && x.Total() == 1200m), default);
    }

    // Тот же сценарий, но с настоящими репозиториями и базой.
    [Fact]
    public async Task Stage2_WithRealRepositories_CheckoutCreatesCorrectOrder()
    {

        await using var context = NewContext();
        var catalog = new EfRepository<CatalogItem>(context);
        var baskets = new EfRepository<Basket>(context);
        var orders = new EfRepository<Order>(context);
        var product = new CatalogItem(1, 1, "Клавиатура", "Игровая клавиатура", 1200m, "keyboard.png");
        await catalog.AddAsync(product);
        var basket = new Basket("topdown@example.com");
        basket.AddItem(product.Id, product.Price, 1);
        await baskets.AddAsync(basket);
        await context.SaveChangesAsync();

        var service = CreateOrderService(baskets, catalog, orders);
        await service.CreateOrderAsync(basket.Id, TestAddress());

        var order = await orders.GetByIdAsync(1);
        Assert.NotNull(order);
        Assert.Equal("topdown@example.com", order!.BuyerId);
        Assert.Equal(1200m, order.Total());
    }

    private static OrderService CreateOrderService(
        IRepository<Basket> baskets,
        IRepository<CatalogItem> catalog,
        IRepository<Order> orders) => new(
        baskets,
        catalog,
        orders,
        new UriComposer(new CatalogSettings { CatalogBaseUrl = "https://localhost" }));

    private static Address TestAddress() =>
        new("Ленина, 1", "Москва", "Москва", "Россия", "101000");

    private static CatalogContext NewContext() => new(new DbContextOptionsBuilder<CatalogContext>()
        .UseInMemoryDatabase($"Kt5-{Guid.NewGuid()}").Options);
}
