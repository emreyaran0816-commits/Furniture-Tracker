using FurnitureTracker.Models;
using SQLite;

namespace FurnitureTracker.Services;

public class Database
{
    private readonly string path;
    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private SQLiteAsyncConnection? connection;

    public Database(string path)
    {
        this.path = path;
    }

    public async Task<SQLiteAsyncConnection> ConnectAsync()
    {
        await gate.WaitAsync();

        try
        {
            if (connection == null)
            {
                SQLiteAsyncConnection newConnection = new SQLiteAsyncConnection(path);
                await newConnection.CreateTableAsync<Product>();
                await AddSampleProductsAsync(newConnection);
                await newConnection.CreateTableAsync<Customer>();
                await AddSampleCustomersAsync(newConnection);
                await newConnection.CreateTableAsync<Order>();
                await AddSampleOrdersAsync(newConnection);
                connection = newConnection;
            }

            return connection;
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task AddSampleProductsAsync(SQLiteAsyncConnection db)
    {
        int count = await db.Table<Product>().CountAsync();
        if (count > 0)
        {
            return;
        }

        List<Product> products = new List<Product>
        {
            new Product { Name = "Compact 3-Seat Sofa", Price = 450, Volume = 0.85, Stock = 120 },
            new Product { Name = "Foldable Armchair", Price = 180, Volume = 0.32, Stock = 200 },
            new Product { Name = "Extendable Dining Table", Price = 320, Volume = 0.41, Stock = 90 },
            new Product { Name = "Glass Coffee Table", Price = 95, Volume = 0.12, Stock = 300 },
            new Product { Name = "2-Door Wardrobe", Price = 380, Volume = 0.95, Stock = 8 }
        };

        await db.InsertAllAsync(products);
    }

    private async Task AddSampleCustomersAsync(SQLiteAsyncConnection db)
    {
        int count = await db.Table<Customer>().CountAsync();
        if (count > 0)
        {
            return;
        }

        List<Customer> customers = new List<Customer>
        {
            new Customer { Name = "Berlin Home GmbH", Email = "orders@berlinhome.example", Country = "Germany" },
            new Customer { Name = "Maison Paris SARL", Email = "achat@maisonparis.example", Country = "France" },
            new Customer { Name = "Dutch Living BV", Email = "info@dutchliving.example", Country = "Netherlands" },
            new Customer { Name = "London Interiors Ltd", Email = "buy@londoninteriors.example", Country = "United Kingdom" }
        };

        await db.InsertAllAsync(customers);
    }

    private async Task AddSampleOrdersAsync(SQLiteAsyncConnection db)
    {
        int count = await db.Table<Order>().CountAsync();
        if (count > 0)
        {
            return;
        }

        List<Order> orders = new List<Order>
        {
            new Order
            {
                CustomerId = 1, CustomerName = "Berlin Home GmbH",
                ProductId = 1, ProductName = "Compact 3-Seat Sofa",
                Quantity = 30, TotalPrice = 13500,
                Date = DateTime.Today.AddDays(-20), Status = OrderStatus.Delivered, IsPaid = true
            },
            new Order
            {
                CustomerId = 2, CustomerName = "Maison Paris SARL",
                ProductId = 3, ProductName = "Extendable Dining Table",
                Quantity = 50, TotalPrice = 16000,
                Date = DateTime.Today.AddDays(-10), Status = OrderStatus.Shipped, IsPaid = false
            },
            new Order
            {
                CustomerId = 3, CustomerName = "Dutch Living BV",
                ProductId = 5, ProductName = "2-Door Wardrobe",
                Quantity = 12, TotalPrice = 4560,
                Date = DateTime.Today.AddDays(-2), Status = OrderStatus.Pending, IsPaid = false
            }
        };

        await db.InsertAllAsync(orders);
    }
}