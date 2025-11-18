
using CleanShop.Application.DTOs;
using CleanShop.Domain.Entities;
using CleanShop.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CleanShop.Application.Services
{
    public sealed class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) => _repo = repo;

        public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken ct = default)
        {
            var list = await _repo.GetAllAsync(ct);
            return list.Select(p => new ProductDto { Id = p.Id, Name = p.Name, Price = p.Price }).ToList();
        }

        public async Task<ProductDto?> GetAsync(Guid id, CancellationToken ct = default)
        {
            var p = await _repo.GetByIdAsync(id, ct);
            return p is null ? null : new ProductDto { Id = p.Id, Name = p.Name, Price = p.Price };
        }

        public async Task<Guid> CreateAsync(string name, decimal price, CancellationToken ct = default)
        {
            var product = new Product(name, price);
            await _repo.AddAsync(product, ct);
            return product.Id;
        }

        public async Task UpdatePriceAsync(Guid id, decimal newPrice, CancellationToken ct = default)
        {
            var p = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Product not found");
            p.UpdatePrice(newPrice);
            await _repo.UpdateAsync(p, ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var p = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Product not found");
            await _repo.DeleteAsync(p, ct);
        }

        public async Task<IReadOnlyList<ProductDto>> SearchByNameAsync(string query, CancellationToken ct = default)
        {
            var list = await _repo.GetAllAsync(ct);

            return list
                .Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                })
                .ToList();
        }




    }
}
