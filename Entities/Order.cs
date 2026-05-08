namespace BakeryAPI;

public class Order
{
    public int OrderId { get; set; }

    public string OrderNumber { get; set; } = "";

    public DateTime OrderDate { get; set; }

    public int CustomerId { get; set; }

    // Nullable så API inte kräver hela Customer objektet
    public Customer? Customer { get; set; }

    public int ProductId { get; set; }

    // Nullable så API inte kräver hela Product objektet
    public Product? Product { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public decimal TotalPrice { get; set; }
}