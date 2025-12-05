using OrderManagement.Orders;

namespace OrderManagement.Decorators;

public class DiscountDecorator : OrderDecorator
{
    private decimal _discount;

    public DiscountDecorator(IOrder order, decimal discount) : base(order)
    {
        _discount = discount;
    }

    public override decimal GetTotalPrice()
    {
        return base.GetTotalPrice() * (1 - _discount);
    }
}
