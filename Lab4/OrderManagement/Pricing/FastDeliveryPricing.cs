using OrderManagement.Orders;

namespace OrderManagement.Pricing
{
    public class FastDeliveryPricing : IPriceStrategy
    {
        private readonly decimal deliveryFee = 5m;
        public decimal Calculate(IOrder order)
        {
            decimal sum = 0;

            foreach (var dish in order.Dishes)
            {
                sum += dish.Price;
            }

            decimal total = sum + deliveryFee;

            return total;
        }
    }
}