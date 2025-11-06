using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductManagement.Api.Models;

namespace ProductManagement.Api.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task AddAsync(Product product);
        void Update(Product product); // EF Core Update là đồng bộ
        void Delete(Product product); // EF Core Delete là đồng bộ
        Task<bool> SaveChangesAsync();
    }
}