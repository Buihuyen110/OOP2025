using Xunit;
using OrderManagement.Orders;
using OrderManagement.States;


public class StateTests
{
    [Fact]
    public void Test1()
    {
        // Начальное состояние должно быть Prepared
        var context = new OrderContext(new PreparedState());

        Assert.IsType<PreparedState>(context.State);
        Assert.Equal("Prepared", context.State.Status);
    }

    [Fact]
    public void Test2()
    {
        // Состояние Prepared должно переходить в Delivered
        var context = new OrderContext(new PreparedState());

        context.NextState();

        Assert.IsType<DeliveredState>(context.State);
        Assert.Equal("Delivered", context.State.Status);
    }

    [Fact]
    public void Test3()
    {
        // Состояние Delivered должно переходить в Completed
        var context = new OrderContext(new PreparedState());

        context.NextState(); // Prepared -> Delivered
        context.NextState(); // Delivered -> Completed

        Assert.IsType<CompletedState>(context.State);
        Assert.Equal("Completed", context.State.Status);
    }

    [Fact]
    public void Test4()
    {
        // Состояние Completed не должно изменяться дальше
        var context = new OrderContext(new CompletedState());

        context.NextState(); // Нет перехода

        Assert.IsType<CompletedState>(context.State);
        Assert.Equal("Completed", context.State.Status);
    }
}
