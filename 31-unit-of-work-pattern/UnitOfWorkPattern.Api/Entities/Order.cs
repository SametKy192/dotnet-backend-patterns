namespace UnitOfWorkPattern.Api.Entities;

public class Order
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    /// <summary>Indicates whether the order has a valid positive quantity and non-negative total.</summary>
    public bool IsValid => Quantity > 0 && TotalAmount >= 0m;
}
