using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SloganSAP.API.Models;
using SloganSAP.API.Services;

namespace SloganSAP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductController : Controller
    {
        public readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            ThreadPool.GetAvailableThreads(
            out int availableWorkers,
            out int availableIoThreads);

            var product = await _productService.GetProducts();
            return Ok(product);
        }
    }
}
