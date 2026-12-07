
using BookstoreWebApplication1.Data;
using Microsoft.EntityFrameworkCore;
using BookstoreWebApplication1.DTOs;
using BookstoreWebApplication1.Models;
using BookstoreWebApplication1.Enums;

namespace BookstoreWebApplication1.Services;

public interface IBasketService
{
    Task<IEnumerable<Basket>> GetAllBaskets(int? userId);
    Task<Basket?> GetBasket(int basketId, int userId, bool isAdmin);
    Task<ServiceError> AddBasketItem(int basketId, BasketItem inputBasketItem, int userId);
}

public class BasketService : IBasketService
{
    private readonly ApplicationDbContext _db;

    public BasketService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Basket>> GetAllBaskets(int? userId)
    {
        if (userId != null)
        {
            return await _db.Baskets
                .Where(ba => ba.UserId == userId)
                .Include(ba => ba.BasketItems)
                .ToListAsync();
        }

        return await _db.Baskets
            .Include(ba => ba.BasketItems)
            .ToListAsync();
    }

    public async Task<Basket?> GetBasket(int basketId, int userId, bool isAdmin)
    {
        var basket = await _db.Baskets
            .Include(ba => ba.BasketItems)
            .FirstOrDefaultAsync(ba => ba.Id == basketId && (ba.UserId == userId || isAdmin)); //basket either belongs to user or is being fetched by admin

        return basket;
    }

    public async Task<ServiceError> AddBasketItem(int basketId, BasketItem inputBasketItem, int userId)
    {
        var basket = await _db.Baskets.FirstOrDefaultAsync(ba => ba.Id == basketId && ba.UserId == userId);
        if (basket is null) return ServiceError.BasketNotFound;

        var basketItem = new BasketItem
        {
            Quantity = inputBasketItem.Quantity,
            BasketId = basket.Id,
            BookId = inputBasketItem.BookId
        };

        basket.BasketItems.Add(basketItem);

        await _db.SaveChangesAsync();
        return ServiceError.None;
    }
}
