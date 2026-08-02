using System.Collections.Generic;
using System.Threading.Tasks;
using FlutterBackend.Models;

namespace FlutterBackend.Repositories
{
    public interface IProductRepository
    {
        Task<Product> AddAsync(Product product);
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
