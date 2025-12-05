namespace OrderManagement.States
{
    public class PreparedState : IOrderState
    {
        public string Status => "Prepared";
        public void Next(OrderContext context) => context.State = new DeliveredState();
    }
}