using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Data;
public sealed class ProductRepository(ApplicationDbContext db) : IProductRepository
{
 public IQueryable<Product> Query() => db.Products;
 public Task<Product?> FindAsync(int id, CancellationToken ct) => db.Products.FindAsync([id], ct).AsTask();
 public Task AddAsync(Product product, CancellationToken ct) { db.Products.Add(product); return Task.CompletedTask; }
 public void Remove(Product product) => db.Products.Remove(product);
 public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
