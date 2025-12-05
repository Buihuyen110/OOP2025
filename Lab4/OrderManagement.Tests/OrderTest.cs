using Xunit;
using OrderManagement.Models;
using OrderManagement.Orders;

public class OrderTests
{
    [Fact]
    public void AddDish()
    //ShouldIncreaseDishCount
    {
        // Arrange
        var order = new StandardOrder(1, new Customer("Alice", "mail@test.com"));
        var dish = new Dish("Pizza", 10);

        // Act
        order.AddDish(dish);

        // Assert
        Assert.Single(order.Dishes);

    }

    [Fact]
    public void CalculateTotal()
    //ShouldReturnCorrectSum
    {
        var order = new StandardOrder(1, new Customer("Bob", "bob@test.com"));

        order.AddDish(new Dish("Burger", 8));
        order.AddDish(new Dish("Fries", 4));

        order.CalculateTotal();

        Assert.Equal(12, order.TotalPrice);
    }

    [Fact]
    public void Factory()
    //ShouldCreateFastDeliveryOrder
    {
        var customer = new Customer("John", "john@mail.com");

        var order = OrderFactory.CreateOrder(OrderType.FastDelivery, 5, customer);

        Assert.IsType<FastDeliveryOrder>(order);
    }

    [Fact]
    public void FastDeliveryOrder()
    //ShouldAddDeliveryFee
    {
        var order = new FastDeliveryOrder(3, new Customer("Anna", "anna@mail.com"));

        order.AddDish(new Dish("Soup", 6));
        order.AddDish(new Dish("Bread", 2));

        order.CalculateTotal();

        Assert.Equal(13, order.TotalPrice); // 6 + 2 + 5 fee
    }

    

}

