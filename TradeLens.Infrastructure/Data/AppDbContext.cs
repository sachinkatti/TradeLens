using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TradeLens.Domain;

namespace TradeLens.Infrastructure
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly ICurrentUserService _currentUser;

        public AppDbContext(DbContextOptions<AppDbContext> options,
                            ICurrentUserService currentUser) : base(options)
        {
            _currentUser = currentUser;
        }

        public DbSet<Trade> Trades => Set<Trade>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);   // creates the Identity tables

            builder.Entity<ApplicationUser>(e =>
            {
                e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            });

            builder.Entity<Trade>(e =>
            {
                e.HasKey(t => t.TradeId);
                e.Property(t => t.UserId).HasMaxLength(450).IsRequired();
                e.Property(t => t.Symbol).HasMaxLength(50).IsRequired();
                e.Property(t => t.Side).HasMaxLength(10).IsRequired();
                e.Property(t => t.EntryPrice).HasPrecision(18, 2);
                e.Property(t => t.ExitPrice).HasPrecision(18, 2);
                e.HasIndex(t => new { t.UserId, t.TradeDate });

                e.HasOne<ApplicationUser>().WithMany()
                    .HasForeignKey(t => t.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Every query only sees the signed-in user's active trades
                e.HasQueryFilter(t => t.IsActive && t.UserId == _currentUser.UserId);
            });

            builder.Entity<RefreshToken>(e =>
            {
                e.HasKey(r => r.RefreshTokenId);
                e.Property(r => r.UserId).HasMaxLength(450).IsRequired();
                e.Property(r => r.TokenHash).HasMaxLength(128).IsRequired();
                e.HasIndex(r => r.TokenHash).IsUnique();

                e.HasOne(r => r.User).WithMany()
                    .HasForeignKey(r => r.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        public override Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            // New trades are stamped with the signed-in user
            foreach (var entry in ChangeTracker.Entries<Trade>().Where(e => e.State == EntityState.Added))
            {
                if (string.IsNullOrEmpty(entry.Entity.UserId))
                    entry.Entity.UserId = _currentUser.UserId
                        ?? throw new InvalidOperationException("No signed-in user for this operation.");
            }

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        entry.Entity.CreatedBy = _currentUser.UserId;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        entry.Entity.UpdatedBy = _currentUser.UserId;
                        break;

                    case EntityState.Deleted:   // soft delete
                        entry.State = EntityState.Modified;
                        entry.Entity.IsActive = false;
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        entry.Entity.UpdatedBy = _currentUser.UserId;
                        break;
                }
            }
            return base.SaveChangesAsync(ct);
        }
    }
}