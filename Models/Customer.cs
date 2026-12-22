using SQLite;

namespace FurnitureTracker.Models;

[Table("customers")]
public class Customer
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(100)]
    public string Name { get; set; } = "";

    [MaxLength(100)]
    public string Email { get; set; } = "";

    [MaxLength(50)]
    public string Country { get; set; } = "";
}