using FurnitureTracker.Models;

namespace FurnitureTracker.Services;

public class InMemoryProductRepository : IProductRepository
{
    private List<Product> products = new List<Product>
    {
        new Product { Id = 1, Name = "Compact 3-Seat Sofa", Price = 450, Volume = 0.85, Stock = 120 },
        new Product { Id = 2, Name = "Foldable Armchair", Price = 180, Volume = 0.32, Stock = 200 },
        new Product { Id = 3, Name = "Extendable Dining Table", Price = 320, Volume = 0.41, Stock = 90 },
        new Product { Id = 4, Name = "Glass Coffee Table", Price = 95, Volume = 0.12, Stock = 300 },
        new Product { Id = 5, Name = "2-Door Wardrobe", Price = 380, Volume = 0.95, Stock = 8 }
    };

    private int nextId = 6;

    public Task<List<Product>> GetAllAsync()
    {
        List<Product> sorted = products.OrderBy(p => p.Name).ToList();
        return Task.FromResult(sorted);
    }

    public Task SaveAsync(Product product)
    {
        if (product.Id == 0)
        {
            product.Id = nextId;
            nextId++;
            products.Add(product);
        }
        else
        {
            int index = products.FindIndex(p => p.Id == product.Id);
            if (index >= 0)
            {
                products[index] = product;
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        products.RemoveAll(p => p.Id == id);
        return Task.CompletedTask;
    }
}