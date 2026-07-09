using System.Collections.Generic;
using EasyShop.Abstractions;
using EasyShop.Models;

namespace EasyShop.Services
{
    public class ProductService : IProductService
    {
        private List<Product> _products = new List<Product>();
        public void AddProduct(Product product) => _products.Add(product);
    }
}