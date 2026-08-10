using CoreWebApi.Application.Interfaces;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Infrastructure.Data; // AppDbContext'in bulunduğu yer

namespace CoreWebApi.Infrastructure.Repositories
{
    // Sınıfımızın IProductRepository sözleşmesini imzaladığını (:) ile belirtiyoruz.
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        // Dependency Injection (Bağımlılık Enjeksiyonu) ile veritabanı bağlantımızı alıyoruz
        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAll()
        {
            return _context.Products.ToList();
        }

        public Product? GetById(int id)
        {
            return _context.Products.Find(id);
        }

        public void Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges(); // Değişiklikleri SQL'e kaydet
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }
    }
}