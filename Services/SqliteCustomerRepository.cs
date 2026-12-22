using FurnitureTracker.Models;
using SQLite;

namespace FurnitureTracker.Services;

public class SqliteCustomerRepository : ICustomerRepository
{
    private readonly Database database;

    public SqliteCustomerRepository(Database database)
    {
        this.database = database;
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        SQLiteAsyncConnection db = await database.ConnectAsync();
        return await db.Table<Customer>().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task SaveAsync(Customer customer)
    {
        SQLiteAsyncConnection db = await database.ConnectAsync();

        if (customer.Id == 0)
        {
            await db.InsertAsync(customer);
        }
        else
        {
            await db.UpdateAsync(customer);
        }
    }

    public async Task DeleteAsync(int id)
    {
        SQLiteAsyncConnection db = await database.ConnectAsync();
        await db.DeleteAsync<Customer>(id);
    }
}