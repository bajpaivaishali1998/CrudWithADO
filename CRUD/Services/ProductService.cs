using CRUD.Models;
using CRUD.Repositories;

namespace CRUD.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Product>> GetAllAsync()
            => await _repo.GetAllAsync();

        public async Task<Product?> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);

        public async Task<bool> AddAsync(Product p)
            => await _repo.AddAsync(p) > 0;

        public async Task<bool> UpdateAsync(Product p)
            => await _repo.UpdateAsync(p) > 0;

        public async Task<bool> DeleteAsync(int id)
            => await _repo.DeleteAsync(id) > 0;
    }
}
