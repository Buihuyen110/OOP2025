using OrderManagement.Models;
using System.Collections.Generic;
using System.Linq;

namespace OrderManagement.Orders;

public class StandardOrder : IOrder
{
    public int Id { get; }            // thêm Id
    public Customer Customer { get; }
    public List<Dish> Dishes { get; } = new List<Dish>();
    public decimal TotalPrice { get; set; }

    public StandardOrder(int id, Customer customer)   // constructor nhận id
    {
        Id = id;
        Customer = customer;
    }

    public void AddDish(Dish dish) => Dishes.Add(dish);
    public void CalculateTotal() => TotalPrice = Dishes.Sum(d => d.Price);
    public decimal GetTotalPrice() => TotalPrice;
}

