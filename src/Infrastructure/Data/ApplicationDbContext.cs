using Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Data;
public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Item> Items => Set<Item>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>(e => { e.ToTable("Product"); e.HasKey(x => x.Id); e.Property(x => x.ProductName).HasMaxLength(255).IsRequired(); e.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired(); e.Property(x => x.ModifiedBy).HasMaxLength(100); e.HasIndex(x => x.ProductName); });
        b.Entity<Item>(e => { e.ToTable("Item"); e.HasKey(x => x.Id); e.HasOne(x => x.Product).WithMany(x => x.Items).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade); });
    }
}
