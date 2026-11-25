namespace Biergarten.Api.Domain.Entities;

public sealed class RefreshToken
{
    // PK
    public Guid UserRefreshTokenId { get; set; }

    // FK References
    public Guid UserAccountId { get; set; }

    // Attributes
    public DateTime Expiry { get; set; }
    public string Hash { get; set; } = string.Empty;
    public DateTime? RevokedAt { get; set; }

    // Audit Fields
    public DateTime CreatedAt { get; set; }
    public byte[]? RowVersion { get; set; }
}
