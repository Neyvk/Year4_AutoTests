using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.ApplicationCore.Exceptions;
using Microsoft.eShopWeb.ApplicationCore.Services;
using Microsoft.eShopWeb.Infrastructure.Data;
using Xunit;

namespace Microsoft.eShopWeb.BigBangIntegrationTests;

public class EshopCheckoutBigBangTests
{
    [Fact]
    public async Task CatalogBasketAndOrderWorkTogether()
    {
        await using var context = CreateContext();
        var catalogRepository = new EfRepository<CatalogItem>(context);
        var basketRepository = new EfRepository<Basket>(context);
        var orderRepository = new EfRepository<Order>(context);
        var orderService = CreateOrderService(basketRepository, catalogRepository, orderRepository);

        var product = new CatalogItem(1, 1, "Механическая клавиатура", "Клавиатура", 1200m,
            "http://catalogbaseurltobereplaced/keyboard.png");
        await catalogRepository.AddAsync(product);

        var basket = new Basket("student@example.com");
        basket.AddItem(product.Id, product.Price, 2);
        await basketRepository.AddAsync(basket);
        await context.SaveChangesAsync();

        await orderService.CreateOrderAsync(basket.Id,
            new Address("Ленина, 1", "Москва", "Москва", "Россия", "101000"));

        var order = await orderRepository.GetByIdAsync(1);
        if (order is null)
            throw new InvalidOperationException("Заказ не сохранился в eShopOnWeb");
        Assert.Equal("student@example.com", order.BuyerId);
        Assert.Single(order.OrderItems);
        Assert.Equal("Клавиатура", order.OrderItems.Single().ItemOrdered.ProductName);
        Assert.Equal(2400m, order.Total());
    }

    [Fact]
    public async Task EmptyBasketIsRejectedByRealOrderService()
    {
        await using var context = CreateContext();
        var basketRepository = new EfRepository<Basket>(context);
        var catalogRepository = new EfRepository<CatalogItem>(context);
        var orderRepository = new EfRepository<Order>(context);
        var orderService = CreateOrderService(basketRepository, catalogRepository, orderRepository);

        var basket = new Basket("empty@example.com");
        await basketRepository.AddAsync(basket);
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<EmptyBasketOnCheckoutException>(() => orderService.CreateOrderAsync(
            basket.Id,
            new Address("Ленина, 1", "Москва", "Москва", "Россия", "101000")));
    }

    private static OrderService CreateOrderService(
        EfRepository<Basket> basketRepository,
        EfRepository<CatalogItem> catalogRepository,
        EfRepository<Order> orderRepository)
    {
        return new OrderService(
            basketRepository,
            catalogRepository,
            orderRepository,
            new UriComposer(new CatalogSettings { CatalogBaseUrl = "https://localhost" }));
    }

    private static CatalogContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<CatalogContext>()
            .UseInMemoryDatabase($"Kt4BigBang-{Guid.NewGuid()}")
            .Options;
        return new CatalogContext(options);
    }
}
