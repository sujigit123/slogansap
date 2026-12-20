using SloganSAP.API.Models.DTOs;

namespace SloganSAP.API.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductDTO>> GetProducts();
        Task<ProductDTO> GetProductById(int id);
        Task<IEnumerable<ProductDTO>> GetProductByName(string name);
        Task<int> AddProduct(ProductDTO product);
        Task<int> UpdateProduct(ProductDTO product); 
        Task<int> DeleteProduct(int id);

    }
}
