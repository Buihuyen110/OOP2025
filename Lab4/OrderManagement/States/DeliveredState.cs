namespace OrderManagement.States
{
    public class DeliveredState : IOrderState
    {
        public string Status => "Delivered";
        public void Next(OrderContext context) => context.State = new CompletedState();
    }

}