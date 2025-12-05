using OrderManagement.Orders;

namespace OrderManagement.Pricing
{
    public interface IPriceStrategy
    {
        decimal Calculate(IOrder order);
    }
}