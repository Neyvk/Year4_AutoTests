using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.ApplicationCore.Exceptions;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Services;
using Microsoft.eShopWeb.ApplicationCore.Specifications;
using Microsoft.eShopWeb.Infrastructure.Data;
using NSubstitute;
using Xunit;

namespace KT7.Hybrid;

public class HybridTests
{
    [Fact]
    public async Task HybridTest()
    {
        await using var context = NewContext();
        var catalog = new EfRepository<CatalogItem>(context);
        var baskets = new EfRepository<Basket>(context);
        var orders = new EfRepository<Order>(context);
        var product = new CatalogItem(1, 1, "Описание", "Наушники", 800m, "headphones.png");
        await catalog.AddAsync(product);
        var basket = new Basket("hybrid@example.com");
        basket.AddItem(product.Id, product.Price, 1);
        await baskets.AddAsync(basket);
        await context.SaveChangesAsync();

        var service = CreateOrderService(baskets, catalog, orders);
        await service.CreateOrderAsync(basket.Id, TestAddress());

        var order = await orders.GetByIdAsync(1);
        Assert.NotNull(order);
        Assert.Equal("hybrid@example.com", order!.BuyerId);
        Assert.Single(order.OrderItems);
    }

    [Fact]
    public async Task Negative_EmptyBasketIsRejected()
    {
        await using var context = NewContext();
        var catalog = new EfRepository<CatalogItem>(context);
        var baskets = new EfRepository<Basket>(context);
        var orders = new EfRepository<Order>(context);
        var emptyBasket = new Basket("empty-hybrid@example.com");
        await baskets.AddAsync(emptyBasket);
        await context.SaveChangesAsync();

        var service = CreateOrderService(baskets, catalog, orders);

        await Assert.ThrowsAsync<EmptyBasketOnCheckoutException>(() =>
            service.CreateOrderAsync(emptyBasket.Id, TestAddress()));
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
        .UseInMemoryDatabase($"Kt7-{Guid.NewGuid()}").Options);
}
