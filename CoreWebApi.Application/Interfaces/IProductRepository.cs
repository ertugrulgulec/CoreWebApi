using CoreWebApi.Domain.Entities;
using System.Collections.Generic;

namespace CoreWebApi.Application.Interfaces
{
    public interface IProductRepository
    {
        // CRUD (Create, Read, Update, Delete) şablonlarımız
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}