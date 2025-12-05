using OrderManagement.Orders;

namespace OrderManagement.Pricing
{
    public class StandardPricing : IPriceStrategy
    {
        public decimal Calculate(IOrder order)
        {
            decimal total = 0;

            foreach (var dish in order.Dishes)
            {
                total += dish.Price;
            }

            return total;
        }
    }
}