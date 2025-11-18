using CleanShop.Application.DTOs;


namespace CleanShop.Application.Services
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<ProductDto>> SearchByNameAsync(string query, CancellationToken ct = default);
        Task<ProductDto?> GetAsync(Guid id, CancellationToken ct = default);
        Task<Guid> CreateAsync(string name, decimal price, CancellationToken ct = default);
        Task UpdatePriceAsync(Guid id, decimal newPrice, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);

    }
}
