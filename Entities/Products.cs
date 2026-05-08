namespace BakeryAPI;

public class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = "";
    public decimal Price { get; set; }

    public double Weight { get; set; }

    public int PackageSize { get; set; }

    public DateTime ExpirationDate { get; set; }

    public DateTime ProductionDate { get; set; }

    public List<Order> Orders { get; set; } = new();
}