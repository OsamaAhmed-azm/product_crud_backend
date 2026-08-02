using System.Collections.Generic;
using System.Threading.Tasks;
using FlutterBackend.DTOs;
using FlutterBackend.Models;

namespace FlutterBackend.Services
{
    public interface IProductService
    {
        Task<Product> CreateAsync(CreateProductDto dto);
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task UpdateAsync(UpdateProductDto dto);
        Task DeleteAsync(int id);
    }
}
