using OrderManagement.Models;
using System.Collections.Generic;
using System.Linq;
using OrderManagement.Orders;

namespace OrderManagement.Orders;

public class FastDeliveryOrder : IOrder
{
    public int Id { get; }
    public Customer Customer { get; }
    public List<Dish> Dishes { get; } = new List<Dish>();
    public decimal TotalPrice { get; set; }

    private decimal _deliveryFee = 5m;

    public FastDeliveryOrder(int id, Customer customer)   // constructor nhận id
    {
        Id = id;
        Customer = customer;
    }

    public void AddDish(Dish dish) => Dishes.Add(dish);
    public void CalculateTotal() => TotalPrice = Dishes.Sum(d => d.Price) + _deliveryFee;
    public decimal GetTotalPrice() => TotalPrice;
}
