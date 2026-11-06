namespace GlobalExceptionHandling.Application.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    /// <summary>Indicates whether the product has a valid non-empty name.</summary>
    public bool HasValidName => !string.IsNullOrWhiteSpace(Name);
}
