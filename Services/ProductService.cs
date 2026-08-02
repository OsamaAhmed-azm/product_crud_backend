using System.Collections.Generic;
using System.Threading.Tasks;
using FlutterBackend.DTOs;
using FlutterBackend.Models;
using FlutterBackend.Repositories;

namespace FlutterBackend.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<Product> CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };

            return await _repo.AddAsync(product);
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateAsync(UpdateProductDto dto)
        {
            var existing = await _repo.GetByIdAsync(dto.Id);
            if (existing == null) return;
            existing.Name = dto.Name;
            existing.Price = dto.Price;
            await _repo.UpdateAsync(existing);
        }
    }
}
