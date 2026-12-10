using Microsoft.EntityFrameworkCore;

namespace pasteBin.Models
{
    public class PasteBinContext : DbContext
    {
        public PasteBinContext(DbContextOptions<PasteBinContext> options) : base(options) { }

        public DbSet<Item> Items { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Match the schema the EF6 migrations created, so existing databases keep working.
            modelBuilder.Entity<Item>(e =>
            {
                e.ToTable("Items", "dbo");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(128);
                e.Property(x => x.Date).HasColumnType("datetime");
                e.Property(x => x.ExpiresAt).HasColumnType("datetime");
                e.HasIndex(x => x.ExpiresAt);
                e.Property(x => x.Theme).HasMaxLength(10);
            });
        }
    }
}
