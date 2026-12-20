using SloganSAP.API.Models.DTOs;
using SloganSAP.API.Repositories;

namespace SloganSAP.API.Services
{
    
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository) 
        { 
            _productRepository = productRepository;
        }

        public Task<int> AddProduct(ProductDTO product)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteProduct(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ProductDTO> GetProductById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ProductDTO>> GetProductByName(string name)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ProductDTO>> GetProducts()
        {
            return await _productRepository.GetProducts();
        }

        public Task<int> UpdateProduct(ProductDTO product)
        {
            throw new NotImplementedException();
        }
    }
}
