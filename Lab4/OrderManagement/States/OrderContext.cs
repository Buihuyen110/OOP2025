using OrderManagement.Orders;

namespace OrderManagement.States
{
    public class OrderContext
    {
        public IOrderState State { get; set; }
        public OrderContext(IOrderState state) => State = state;

        public void NextState() => State.Next(this);
    }
}