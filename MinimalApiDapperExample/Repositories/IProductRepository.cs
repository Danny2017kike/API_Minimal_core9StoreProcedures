using MinimalApiDapperExample.Entities;
using MinimalApiDapperExample.Models;

namespace MinimalApiDapperExample.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<int> CreateAsync(ProductCreateDto dto);

        Task UpdateAsync(int id, ProductUpdateDto dto);

        Task DeleteAsync(int id);
    }
}