using OrderManagement.Orders;

namespace OrderManagement.States
{
    public interface IOrderState
    {
        void Next(OrderContext context);
        string Status { get; }
    }
}