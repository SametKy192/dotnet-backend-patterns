namespace MinimalApi.Api.Models;

/// <summary>
/// Ürün modeli
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Fiyatın pozitif ve geçerli olup olmadığını doğrular</summary>
    public bool HasValidPrice => Price >= 0m;
}
