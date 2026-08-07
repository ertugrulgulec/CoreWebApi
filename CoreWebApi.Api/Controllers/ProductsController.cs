using CoreWebApi.Application.Interfaces;
using CoreWebApi.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CoreWebApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        // Dependency Injection ile az önce sisteme tanıttığımız servisi çağırıyoruz
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _productService.GetAllProducts();
            return Ok(products); // 200 OK durumu ile verileri döner
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound("Ürün bulunamadı."); // 404 Not Found
            }
            return Ok(product);
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            _productService.AddProduct(product);
            return StatusCode(201, "Ürün başarıyla eklendi."); // 201 Created
        }

        [HttpPut]
        public IActionResult Update(Product product)
        {
            _productService.UpdateProduct(product);
            return Ok("Ürün başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _productService.DeleteProduct(id);
            return Ok("Ürün başarıyla silindi.");
        }
    }
}