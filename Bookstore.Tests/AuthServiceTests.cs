using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BookstoreWebApplication1.DTOs;
using BookstoreWebApplication1.Models;
using BookstoreWebApplication1.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace Bookstore.Tests;

public class AuthServiceTests
{
    private static readonly IConfiguration Config = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "test-key-that-is-at-least-32-bytes-long!",
            ["Jwt:Issuer"] = "BookstoreAPI",
            ["Jwt:Audience"] = "BookstoreClient"
        })
        .Build();

    private static async Task<AuthService> CreateServiceWithUser(SqliteConnection connection)
    {
        var db = TestDb.CreateContext(connection);
        var hasher = new PasswordHasher<User>();
        await new UserService(db, hasher).CreateUser(new User { Name = "Kiwi", Email = "kiwi@test.com", Password = "secret123" });
        return new AuthService(db, hasher, new TokenService(Config));
    }

    [Fact]
    public async Task loginReturnsTokenWithRoleWhenPasswordIsCorrect()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var service = await CreateServiceWithUser(connection);

        var token = await service.login(new LoginDTO { Email = "kiwi@test.com", Password = "secret123" });

        Assert.NotNull(token);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "Customer");
    }

    [Fact]
    public async Task loginReturnsNullWhenPasswordIsWrong()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var service = await CreateServiceWithUser(connection);

        var token = await service.login(new LoginDTO { Email = "kiwi@test.com", Password = "wrong" });

        Assert.Null(token);
    }

    [Fact]
    public async Task loginReturnsNullWhenEmailDoesNotExist()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var service = await CreateServiceWithUser(connection);

        var token = await service.login(new LoginDTO { Email = "nobody@test.com", Password = "secret123" });

        Assert.Null(token);
    }
}
