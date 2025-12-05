using Xunit;
using OrderManagement.Orders;
using OrderManagement.Models;
using OrderManagement.Pricing;

public class StrategyTests
{
    [Fact]
    public void Test1()
    {
        // Стандартная стратегия: должна возвращать сумму всех блюд
        var order = new StandardOrder(1, new Customer("A", "a@mail.com"));
        order.AddDish(new Dish("Pizza", 10));
        order.AddDish(new Dish("Tea", 5));

        var strategy = new StandardPricing();
        var result = strategy.Calculate(order);

        Assert.Equal(15m, result);
    }

    [Fact]
    public void Test2()
    {
        // Стратегия быстрой доставки: должна добавить стоимость доставки
        var order = new StandardOrder(2, new Customer("B", "b@mail.com"));
        order.AddDish(new Dish("Burger", 8));
        order.AddDish(new Dish("Fries", 4));

        var strategy = new FastDeliveryPricing();
        var result = strategy.Calculate(order);

        Assert.Equal(17m, result); // 8 + 4 + 5
    }

    [Fact]
    public void Test3()
    {
        // Стандартная стратегия: пустой заказ должен дать сумму 0
        var order = new StandardOrder(3, new Customer("C", "c@mail.com"));

        var strategy = new StandardPricing();
        var result = strategy.Calculate(order);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void Test4()
    {
        // Стратегия быстрой доставки: для пустого заказа должна вернуть только стоимость доставки
        var order = new StandardOrder(4, new Customer("D", "d@mail.com"));

        var strategy = new FastDeliveryPricing();
        var result = strategy.Calculate(order);

        Assert.Equal(5m, result);
    }
}
