using FurnitureTracker.Models;

namespace FurnitureTracker.Services;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync();
    Task SaveAsync(Customer customer);
    Task DeleteAsync(int id);
}