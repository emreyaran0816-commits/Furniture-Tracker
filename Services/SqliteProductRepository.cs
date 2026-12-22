using FurnitureTracker.Models;
using SQLite;

namespace FurnitureTracker.Services;

public class SqliteProductRepository : IProductRepository
{
    private readonly Database database;

    public SqliteProductRepository(Database database)
    {
        this.database = database;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        SQLiteAsyncConnection db = await database.ConnectAsync();
        return await db.Table<Product>().OrderBy(p => p.Name).ToListAsync();
    }

    public async Task SaveAsync(Product product)
    {
        SQLiteAsyncConnection db = await database.ConnectAsync();

        if (product.Id == 0)
        {
            await db.InsertAsync(product);
        }
        else
        {
            await db.UpdateAsync(product);
        }
    }

    public async Task DeleteAsync(int id)
    {
        SQLiteAsyncConnection db = await database.ConnectAsync();
        await db.DeleteAsync<Product>(id);
    }
}