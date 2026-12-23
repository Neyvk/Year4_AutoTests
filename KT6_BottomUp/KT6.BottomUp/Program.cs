using Microsoft.EntityFrameworkCore;
using Microsoft.eShopWeb;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.ApplicationCore.Services;
using Microsoft.eShopWeb.Infrastructure.Data;
using Xunit;

namespace KT6.BottomUp;

public class BottomUpTests
{
    //Демонстрация нижнего этапа, где мы начинаем с реальных репозиториев и контекста EF, а затем добавляем сервисы.
    [Fact]
    public async Task Stage1_RealRepositories_CatalogAndBasketWork()
    {
        
        await using var context = NewContext();
        var catalog = new EfRepository<CatalogItem>(context);
        var baskets = new EfRepository<Basket>(context);
        var product = new CatalogItem(1, 1, "Описание", "Монитор", 3500m, "monitor.png");
        await catalog.AddAsync(product);
        var basket = new Basket("bottomup@example.com");
        basket.AddItem(product.Id, product.Price, 2);
        await baskets.AddAsync(basket);
        await context.SaveChangesAsync();

        var savedProduct = await catalog.GetByIdAsync(product.Id);
        var savedBasket = await baskets.GetByIdAsync(basket.Id);

        Assert.Equal("Монитор", savedProduct!.Name);
        Assert.Equal(2, savedBasket!.Items.Single().Quantity);
    }

    //Демонстрация гибкости тестирования, когда мы можем протестировать сервисы, используя реальные репозитории и контекст EF.
    [Fact]
    public async Task Stage2_RealRepositoriesWithService_CatalogBasketAndOrderWork()
    {
        
        await using var context = NewContext();
        var catalog = new EfRepository<CatalogItem>(context);
        var baskets = new EfRepository<Basket>(context);
        var orders = new EfRepository<Order>(context);
        var product = new CatalogItem(1, 1, "Описание", "Монитор", 3500m, "monitor.png");
        await catalog.AddAsync(product);
        var basket = new Basket("bottomup@example.com");
        basket.AddItem(product.Id, product.Price, 2);
        await baskets.AddAsync(basket);
        await context.SaveChangesAsync();

        var savedProduct = await catalog.GetByIdAsync(product.Id);
        var savedBasket = await baskets.GetByIdAsync(basket.Id);
        Assert.Equal("Монитор", savedProduct!.Name);
        Assert.Equal(2, savedBasket!.Items.Single().Quantity);

        var service = new OrderService(
            baskets,
            catalog,
            orders,
            new UriComposer(new CatalogSettings { CatalogBaseUrl = "https://localhost" }));
        await service.CreateOrderAsync(basket.Id,
            new Address("Ленина, 1", "Москва", "Москва", "Россия", "101000"));

        var order = await orders.GetByIdAsync(1);
        Assert.NotNull(order);
        Assert.Equal("bottomup@example.com", order!.BuyerId);
        Assert.Equal(7000m, order.Total());
    }

    private static CatalogContext NewContext() => new(new DbContextOptionsBuilder<CatalogContext>()
        .UseInMemoryDatabase($"Kt6-{Guid.NewGuid()}").Options);
}
