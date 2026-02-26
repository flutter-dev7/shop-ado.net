using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IProductService
{
    List<Product> GetAll();
    Product? GetById(int id);
    void AddProduct(Product product);
    void UpdateProduct(Product product);
    void DeleteProduct(int id);
}
