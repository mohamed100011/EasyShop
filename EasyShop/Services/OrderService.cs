using System;
using System.Collections.Generic;
using EasyShop.Abstractions;
using EasyShop.Models;

namespace EasyShop.Services
{
    public class OrderService : IOrderService
    {
        private List<Order> _allOrders = new List<Order>();
        private readonly IProductService _productService;

        public OrderService(IProductService productService)
        {
            _productService = productService;
        }

        public Order PlaceOrder(Customer customer, List<OrderItem> items)
        {
            decimal total = 0;
            foreach (var item in items) total += (item.UnitPrice * item.Quantity);

            Order newOrder = new Order
            {
                Id = _allOrders.Count + 1,
                OrderDate = DateTime.Now,
                Customer = customer,
                Items = items,
                TotalAmount = total
            };

            _allOrders.Add(newOrder);
            customer.Orders.Add(newOrder);
            return newOrder;
        }

        public List<Order> GetOrdersByCustomer(int customerId) =>
            _allOrders.FindAll(o => o.Customer.Id == customerId);
    }
}