using Microsoft.EntityFrameworkCore;
using ERPSolutions.Models;

namespace ERPSolutions.Data
{
    /// <summary>
    /// Local SQLite database context for storing offline data when internet is unavailable.
    /// This database is separate from the main SQL Server database and lives on the user's device.
    /// </summary>
    public class OfflineDbContext : DbContext
    {
        public DbSet<OfflineDataModel> OfflineRecords { get; set; }

        public OfflineDbContext(DbContextOptions<OfflineDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OfflineDataModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Endpoint).IsRequired().HasMaxLength(500);
                entity.Property(e => e.HttpMethod).HasMaxLength(10);
                entity.Property(e => e.Payload).IsRequired();
                entity.Property(e => e.DataType).HasMaxLength(100);
                entity.Property(e => e.SyncStatus).HasMaxLength(20).HasDefaultValue("Pending");
                entity.Property(e => e.OfflineRecordId).HasMaxLength(50).IsRequired();
                entity.Property(e => e.UserEmail).HasMaxLength(256);

                // Index for querying pending records
                entity.HasIndex(e => e.SyncStatus);
                entity.HasIndex(e => e.IsSynced);
                entity.HasIndex(e => e.DataType);
            });
        }
    }
}
