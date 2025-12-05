using OrderManagement.Models;
using OrderManagement.Orders;
using System.Collections.Generic;

namespace OrderManagement.Decorators;

public abstract class OrderDecorator : IOrder
{
    protected IOrder _order;

    public OrderDecorator(IOrder order)
    {
        _order = order;
    }

    public virtual Customer Customer => _order.Customer;
    public virtual List<Dish> Dishes => _order.Dishes;
    public virtual decimal TotalPrice
    {
        get => _order.TotalPrice;
        set => _order.TotalPrice = value;
    }

    public virtual void AddDish(Dish dish) => _order.AddDish(dish);
    public virtual void CalculateTotal() => _order.CalculateTotal();
    public virtual decimal GetTotalPrice() => _order.GetTotalPrice();
}
