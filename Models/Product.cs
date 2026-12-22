namespace FurnitureTracker.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public double Volume { get; set; }
    public int Stock { get; set; }
}