namespace OrderManagement.Orders;
using OrderManagement.Models;

public enum OrderType { Standard, FastDelivery }

public static class OrderFactory
{
    public static IOrder CreateOrder(OrderType type, int id, Customer customer)
    {
        switch (type)
        {
            case OrderType.Standard:
                return new StandardOrder(id, customer);
            case OrderType.FastDelivery:
                return new FastDeliveryOrder(id, customer);
            default:
                throw new ArgumentException("Unknown order type");
        }
    }
}
