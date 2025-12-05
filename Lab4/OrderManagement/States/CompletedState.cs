namespace OrderManagement.States
{
    public class CompletedState : IOrderState
    {
        public string Status => "Completed";
        public void Next(OrderContext context)
        {
        }
    }
}