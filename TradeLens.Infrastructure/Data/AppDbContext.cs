using Microsoft.EntityFrameworkCore;
using TradeLens.Domain;

namespace TradeLens.Infrastructure
{
    public class AppDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUser;

        public AppDbContext(DbContextOptions<AppDbContext> options,
                            ICurrentUserService currentUser) : base(options)
        {
            _currentUser = currentUser;
        }

        public DbSet<Trade> Trades => Set<Trade>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Trade>(e =>
            {
                e.HasKey(t => t.TradeId);
                e.HasQueryFilter(t => t.IsActive);   // hide soft-deleted rows
                e.Property(t => t.Symbol).HasMaxLength(50).IsRequired();
                e.Property(t => t.Side).HasMaxLength(10).IsRequired();
                e.Property(t => t.EntryPrice).HasPrecision(18, 2);
                e.Property(t => t.ExitPrice).HasPrecision(18, 2);
            });
        }

        public override Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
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