using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SloganSAP.API.Data;
using SloganSAP.API.Models;
using SloganSAP.API.Models.DTOs;

namespace SloganSAP.API.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly SloganSAPDbContext _dbContext;
        private readonly IMapper _mapper;

        public ProductRepository(SloganSAPDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<int> AddProduct(ProductDTO product)
        {
            return AddProductImpl(product);
        }

        public Task<int> DeleteProduct(int id)
        {
            return DeleteProductImpl(id);
        }

        public Task<ProductDTO> GetProductById(int id)
        {
            return GetProductByIdImpl(id);
        }

        public Task<IEnumerable<ProductDTO>> GetProductByName(string name)
        {
            return GetProductByNameImpl(name);
        }

        public async Task<IEnumerable<ProductDTO>> GetProducts()
        {
            var products = await _dbContext.Products.AsNoTracking().ToListAsync();
            return _mapper.Map<IEnumerable<ProductDTO>>(products);
        }

        public Task<int> UpdateProduct(ProductDTO product)
        {
            return UpdateProductImpl(product);
        }

        // Implementation helpers
        private async Task<int> AddProductImpl(ProductDTO productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();
            return product.Id;
        }

        private async Task<int> DeleteProductImpl(int id)
        {
            var product = await _dbContext.Products.FindAsync(id);
            if (product == null) return 0;
            _dbContext.Products.Remove(product);
            return await _dbContext.SaveChangesAsync();
        }

        private async Task<ProductDTO> GetProductByIdImpl(int id)
        {
            var product = await _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            return product == null ? null : _mapper.Map<ProductDTO>(product);
        }

        private async Task<IEnumerable<ProductDTO>> GetProductByNameImpl(string name)
        {
            var products = await _dbContext.Products.AsNoTracking()
                .Where(p => p.Name.Contains(name))
                .ToListAsync();
            return _mapper.Map<IEnumerable<ProductDTO>>(products);
        }

        private async Task<int> UpdateProductImpl(ProductDTO productDto)
        {
            var existing = await _dbContext.Products.FindAsync(productDto.Id);
            if (existing == null) return 0;
            _mapper.Map(productDto, existing);
            _dbContext.Products.Update(existing);
            return await _dbContext.SaveChangesAsync();
        }
    }
}
