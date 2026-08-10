using CoreWebApi.Application.Interfaces;
using CoreWebApi.Domain.Entities;

namespace CoreWebApi.Application.Services
{
    // Sınıfımızın IProductService sözleşmesini imzaladığını belirtiyoruz.
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        // Dependency Injection ile Repository sözleşmemizi buraya çağırıyoruz.
        // Dikkat et, sınıfa değil SÖZLEŞMEYE (Interface) bağlanıyoruz!
        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _repository.GetAll();
        }

        public Product? GetProductById(int id)
        {
            return _repository.GetById(id);
        }

        public void AddProduct(Product product)
        {
            // İleride buraya iş kuralları yazacağız. 
            // Örneğin: if(product.Price < 0) throw new Exception("Fiyat 0'dan küçük olamaz!");
            _repository.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            _repository.Update(product);
        }

        public void DeleteProduct(int id)
        {
            _repository.Delete(id);
        }
    }
}