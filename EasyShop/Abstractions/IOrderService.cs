using System.Collections.Generic;
using EasyShop.Models;

namespace EasyShop.Abstractions
{
    public interface IOrderService
    {
        Order PlaceOrder(Customer customer, List<OrderItem> items);
        List<Order> GetOrdersByCustomer(int customerId);
    }
}