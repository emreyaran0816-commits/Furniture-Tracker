using SQLite;

namespace FurnitureTracker.Models;

public enum OrderStatus
{
    Pending,
    Shipped,
    Delivered
}

[Table("orders")]
public class Order
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string CustomerName { get; set; } = "";

    public int ProductId { get; set; }

    [MaxLength(60)]
    public string ProductName { get; set; } = "";

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime Date { get; set; }

    public OrderStatus Status { get; set; }

    public bool IsPaid { get; set; }
}