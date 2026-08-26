using Domain.Entities;
namespace Application.Interfaces;
public interface IProductRepository
{
    IQueryable<Product> Query();
    Task<Product?> FindAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Product product, CancellationToken cancellationToken);
    void Remove(Product product);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
