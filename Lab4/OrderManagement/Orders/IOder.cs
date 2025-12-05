using OrderManagement.Models;
using System.Collections.Generic;

namespace OrderManagement.Orders;

public interface IOrder
{
    Customer Customer { get; }
    List<Dish> Dishes { get; }
    decimal TotalPrice { get; set; }

    void AddDish(Dish dish);
    void CalculateTotal();
    decimal GetTotalPrice();
}
