
using BookstoreWebApplication1.Enums;
using BookstoreWebApplication1.Models;
using BookstoreWebApplication1.Services;
using Microsoft.Data.Sqlite;

namespace Bookstore.Tests;

public class OrderServiceTests
{
    [Fact]
    public async Task GetOrder_ReturnsOrder_WhenCustomerOwnsIt()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        using var db = TestDb.CreateContext(connection);

        var order = new Order
        {
            UserId = 1,
            OrderDate = DateTime.UtcNow
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var service = new OrderService(db);

        var result = await service.GetOrder(order.Id, 1, false);

        Assert.NotNull(result);
        Assert.Equal(order.Id, result.Id);
        Assert.Equal(1, result.UserId);
    }

    [Fact]
    public async Task GetOrder_ReturnsNull_WhenCustomerDoesNotOwnOrder()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        using var db = TestDb.CreateContext(connection);

        var order = new Order
        {
            UserId = 1,
            OrderDate = DateTime.UtcNow
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var service = new OrderService(db);

        var result = await service.GetOrder(order.Id, 2, false);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetOrder_ReturnsOrder_WhenUserIsAdmin()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        using var db = TestDb.CreateContext(connection);

        var order = new Order
        {
            UserId = 1,
            OrderDate = DateTime.UtcNow
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var service = new OrderService(db);

        var result = await service.GetOrder(order.Id, 2, true);

        Assert.NotNull(result);
        Assert.Equal(order.Id, result.Id);
    }

    [Fact]
    public async Task getOrderReturnsNullWhenOrderDoesNotExist()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var db = TestDb.CreateContext(connection);
        var service = new OrderService(db);
        var result = await service.GetOrder(999, 1, false);
        Assert.Null(result);
    }

    [Fact]
    public async Task createOrderReturnsBasketNotFoundWhenUserDoesNotOwnBasket()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var db = TestDb.CreateContext(connection);
        var basket = new Basket { UserId = 1 };
        db.Baskets.Add(basket);
        await db.SaveChangesAsync();
        var service = new OrderService(db);

        var result = await service.CreateOrder(basket.Id, 2);

        Assert.Equal(ServiceError.BasketNotFound, result);
    }
}
