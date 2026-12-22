using FurnitureTracker.Models;

namespace FurnitureTracker.Services;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task SaveAsync(Product product);
    Task DeleteAsync(int id);
}