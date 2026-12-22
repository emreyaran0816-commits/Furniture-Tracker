using FurnitureTracker.Models;

namespace FurnitureTracker.Services;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();
    Task SaveAsync(Order order);
    Task DeleteAsync(int id);
}