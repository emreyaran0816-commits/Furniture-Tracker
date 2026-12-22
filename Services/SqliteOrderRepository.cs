using FurnitureTracker.Models;
using SQLite;

namespace FurnitureTracker.Services;

public class SqliteOrderRepository : IOrderRepository
{
    private readonly Database database;

    public SqliteOrderRepository(Database database)
    {
        this.database = database;
    }

    public async Task<List<Order>> GetAllAsync()
    {
        SQLiteAsyncConnection db = await database.ConnectAsync();
        return await db.Table<Order>().OrderByDescending(o => o.Id).ToListAsync();
    }

    public async Task SaveAsync(Order order)
    {
        SQLiteAsyncConnection db = await database.ConnectAsync();

        if (order.Id == 0)
        {
            await db.InsertAsync(order);
        }
        else
        {
            await db.UpdateAsync(order);
        }
    }

    public async Task DeleteAsync(int id)
    {
        SQLiteAsyncConnection db = await database.ConnectAsync();
        await db.DeleteAsync<Order>(id);
    }
}