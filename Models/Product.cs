using SQLite;

namespace FurnitureTracker.Models;

[Table("products")]
public class Product
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(60)]
    public string Name { get; set; } = "";

    public decimal Price { get; set; }

    public double Volume { get; set; }

    public int Stock { get; set; }
}