using BookstoreWebApplication1.DTOs;
using BookstoreWebApplication1.Enums;
using BookstoreWebApplication1.Models;
using BookstoreWebApplication1.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;

namespace Bookstore.Tests;

public class UserServiceTests
{
    [Fact]
    public async Task createUserHashesPasswordAndCreatesBasket()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var db = TestDb.CreateContext(connection);
        var service = new UserService(db, new PasswordHasher<User>());

        var result = await service.CreateUser(new User { Name = "Kiwi", Email = "kiwi@test.com", Password = "secret123" });

        var user = db.Users.Single();
        Assert.Equal(ServiceError.None, result);
        Assert.NotEqual("secret123", user.Password);
        Assert.Equal("Customer", user.Role);
        Assert.True(db.Baskets.Any(b => b.UserId == user.Id));
    }

    [Fact]
    public async Task createUserReturnsEmailTakenWhenEmailExists()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var db = TestDb.CreateContext(connection);
        var service = new UserService(db, new PasswordHasher<User>());
        await service.CreateUser(new User { Name = "Kiwi", Email = "kiwi@test.com", Password = "secret123" });

        var result = await service.CreateUser(new User { Name = "Other", Email = "kiwi@test.com", Password = "secret456" });

        Assert.Equal(ServiceError.EmailTaken, result);
    }

    [Fact]
    public async Task updateUserHashesNewPassword()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var db = TestDb.CreateContext(connection);
        var hasher = new PasswordHasher<User>();
        var service = new UserService(db, hasher);
        await service.CreateUser(new User { Name = "Kiwi", Email = "kiwi@test.com", Password = "secret123" });
        var user = db.Users.Single();

        await service.UpdateUser(user.Id, new UserDTO { Password = "newpass123" });

        Assert.NotEqual("newpass123", user.Password);
        Assert.Equal(PasswordVerificationResult.Success, hasher.VerifyHashedPassword(user, user.Password, "newpass123"));
    }
}
