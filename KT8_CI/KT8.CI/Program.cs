using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb.ApplicationCore;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.ApplicationCore.Services;
using Microsoft.eShopWeb.Infrastructure.Data;
using Xunit;

namespace KT8.CI;

public class ContinuousIntegrationTests
{
    [Fact]
    public async Task CiEshopTest()
    {
        await using var context = new CatalogContext(new DbContextOptionsBuilder<CatalogContext>()
            .UseInMemoryDatabase($"Kt8-{Guid.NewGuid()}").Options);
        var catalog = new EfRepository<CatalogItem>(context);
        var baskets = new EfRepository<Basket>(context);
        var orders = new EfRepository<Order>(context);
        var product = new CatalogItem(1, 1, "Мышь", "Описание", 500m, "mouse.png");
        await catalog.AddAsync(product);
        var basket = new Basket("ci@example.com");
        basket.AddItem(product.Id, product.Price, 1);
        await baskets.AddAsync(basket);
        await context.SaveChangesAsync();

        var service = new OrderService(baskets, catalog, orders,
            new UriComposer(new CatalogSettings { CatalogBaseUrl = "https://localhost" }));
        await service.CreateOrderAsync(basket.Id,
            new Address("Ленина, 1", "Москва", "Москва", "Россия", "101000"));

        Assert.NotNull(await orders.GetByIdAsync(1));
    }
}
