namespace JwtAuth.Application.Models;

/// <summary>
/// Refresh token — access token süresi dolunca yenisini almak için kullanılır.
/// Veritabanında saklanır, tek kullanımlık.
/// </summary>
public class RefreshToken
{
    public int Id { get; set; }

    /// <summary>
    /// Token değeri — güvenli rastgele string
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Hangi kullanıcıya ait
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Son kullanma tarihi — süresi geçmişse geçersiz
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Kullanıldı mı — token rotation için
    /// </summary>
    public bool IsUsed { get; set; }

    /// <summary>
    /// İptal edildi mi — logout için
    /// </summary>
    public bool IsRevoked { get; set; }

    /// <summary>Token'ın süresinin dolup dolmadığını döner</summary>
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    /// <summary>Token'ın hala geçerli ve kullanılabilir olup olmadığını döner</summary>
    public bool IsActive => !IsUsed && !IsRevoked && !IsExpired;
}
