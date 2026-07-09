using System;
using System.Collections.Generic;
using EasyShop.Models;
using EasyShop.Services;
using EasyShop.Abstractions;

namespace EasyShop
{
    class Program
    {
        static void Main(string[] args)
        {
            IProductService productService = new ProductService();
            IOrderService orderService = new OrderService(productService);
            Customer myCustomer = new Customer { Id = 1, Name = "Ahmed" };

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n1.Add Product | 2.Place Order | 3.View Orders | 4.Exit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        productService.AddProduct(new Product { Name = "TestItem", Price = 100 });
                        Console.WriteLine("Product Added!");
                        break;
                    case "2":
                        var items = new List<OrderItem> { new OrderItem { Product = new Product { Name = "TestItem" }, Quantity = 1, UnitPrice = 100 } };
                        orderService.PlaceOrder(myCustomer, items);
                        Console.WriteLine("Order Placed!");
                        break;
                    case "3":
                        var orders = orderService.GetOrdersByCustomer(myCustomer.Id);
                        foreach (var o in orders) Console.WriteLine($"Order ID: {o.Id}, Total: {o.TotalAmount}");
                        break;
                    case "4": running = false; break;
                }
            }
        }
    }
}