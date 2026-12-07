using BookstoreWebApplication1.Enums;
using BookstoreWebApplication1.Models;
using BookstoreWebApplication1.Services;
using Microsoft.Data.Sqlite;

namespace Bookstore.Tests;

public class BasketServiceTests
{
    [Fact]
    public async Task getBasketReturnsNullWhenUserDoesNotOwnIt()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var db = TestDb.CreateContext(connection);
        var basket = new Basket { UserId = 1 };
        db.Baskets.Add(basket);
        await db.SaveChangesAsync();
        var service = new BasketService(db);

        Assert.Null(await service.GetBasket(basket.Id, 2, false));
        Assert.NotNull(await service.GetBasket(basket.Id, 1, false));
        Assert.NotNull(await service.GetBasket(basket.Id, 2, true));
    }

    [Fact]
    public async Task addBasketItemReturnsNotFoundWhenUserDoesNotOwnBasket()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var db = TestDb.CreateContext(connection);
        var basket = new Basket { UserId = 1 };
        db.Baskets.Add(basket);
        await db.SaveChangesAsync();
        var service = new BasketService(db);

        var result = await service.AddBasketItem(basket.Id, new BasketItem { BookId = 1, Quantity = 1 }, 2);

        Assert.Equal(ServiceError.BasketNotFound, result);
    }
}
