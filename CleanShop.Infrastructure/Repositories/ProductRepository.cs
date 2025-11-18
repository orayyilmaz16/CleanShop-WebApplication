using CleanShop.Domain.Entities;
using CleanShop.Domain.Repositories;
using CleanShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace CleanShop.Infrastructure.Repositories 
{
    public sealed class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) => _db = db;

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

        public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default) =>
            await _db.Products.AsNoTracking().ToListAsync(ct);

        public async Task AddAsync(Product product, CancellationToken ct = default)
        {
            await _db.Products.AddAsync(product, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Product product, CancellationToken ct = default)
        {
            _db.Products.Update(product);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Product product, CancellationToken ct = default)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync(ct);
        }


    }
}
