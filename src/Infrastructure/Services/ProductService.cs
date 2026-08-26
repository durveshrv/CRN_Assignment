using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Services;
public sealed class ProductService(IProductRepository repo) : IProductService
{
 public async Task<PagedResult<ProductResponse>> GetAsync(int page,int pageSize,string? search,CancellationToken ct){var q=repo.Query().AsNoTracking();if(!string.IsNullOrWhiteSpace(search))q=q.Where(p=>p.ProductName.Contains(search));var total=await q.CountAsync(ct);var data=await q.OrderByDescending(p=>p.CreatedOn).Skip((page-1)*pageSize).Take(pageSize).Select(Map).ToListAsync(ct);return new(data,page,pageSize,total);}
 public Task<ProductResponse?> GetByIdAsync(int id,CancellationToken ct)=>repo.Query().AsNoTracking().Where(p=>p.Id==id).Select(Map).SingleOrDefaultAsync(ct);
 public async Task<ProductResponse> CreateAsync(CreateProductRequest r,string user,CancellationToken ct){var p=new Product(r.ProductName,user);await repo.AddAsync(p,ct);await repo.SaveChangesAsync(ct);return ToResponse(p);}
 public async Task<ProductResponse?> UpdateAsync(int id,UpdateProductRequest r,string user,CancellationToken ct){var p=await repo.FindAsync(id,ct);if(p is null)return null;p.Update(r.ProductName,user);await repo.SaveChangesAsync(ct);return ToResponse(p);}
 public async Task<bool> DeleteAsync(int id,CancellationToken ct){var p=await repo.FindAsync(id,ct);if(p is null)return false;repo.Remove(p);await repo.SaveChangesAsync(ct);return true;}
 private static readonly System.Linq.Expressions.Expression<Func<Product,ProductResponse>> Map=p=>new(p.Id,p.ProductName,p.CreatedBy,p.CreatedOn,p.ModifiedBy,p.ModifiedOn);
 private static ProductResponse ToResponse(Product p)=>new(p.Id,p.ProductName,p.CreatedBy,p.CreatedOn,p.ModifiedBy,p.ModifiedOn);
}
