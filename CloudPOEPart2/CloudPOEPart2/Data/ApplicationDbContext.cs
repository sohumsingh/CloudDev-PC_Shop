using CloudPOEPart2.Models;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<CustomerProfile> CustomerProfiles { get; set; }
    public DbSet<ProductInfo> Products { get; set; }
    public DbSet<FileRecord> Files { get; set; }
    public DbSet<OrderQueue> OrderQueues { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<CustomerProfile>().Ignore(c => c.ETag);
    base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ProductInfo>().Ignore(p => p.ETag);

        // Mark CustomerProfile as keyless
        modelBuilder.Entity<CustomerProfile>().HasNoKey();

        // Ensure ETag is ignored
        modelBuilder.Entity<CustomerProfile>().Ignore(c => c.ETag);

        base.OnModelCreating(modelBuilder);

        // Mark ProductInfo as keyless
        modelBuilder.Entity<ProductInfo>().HasNoKey();

        // Ensure ETag is ignored
        modelBuilder.Entity<ProductInfo>().Ignore(p => p.ETag);

        base.OnModelCreating(modelBuilder);

    }

}
