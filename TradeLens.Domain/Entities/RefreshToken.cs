namespace TradeLens.Domain
{
    public class RefreshToken : BaseEntity
    {
        public int RefreshTokenId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string TokenHash { get; set; } = string.Empty;   // we store a hash, never the token itself
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }

        public ApplicationUser? User { get; set; }
    }
}