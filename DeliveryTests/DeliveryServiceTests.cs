using OrderDeliverySystemLib.models;
using OrderDeliverySystemLib.services;

public class DeliveryServiceTests
{
    private DeliveryService CreateService() => new DeliveryService(new List<Delivery>
    {
        new Delivery("ORD001", "Alice Smith",  10, 2.5m,  true),
        new Delivery("ORD002", "Bob Jones",    20, 8.0m,  false),
        new Delivery("ORD003", "Carol White",  30, 1.2m,  true),
        new Delivery("ORD004", "Dave Brown",   40, 15.0m, false),
        new Delivery("ORD005", "Eve Davis",    50, 5.5m,  true)
    });

    // --- GetDeliveredOrders ---

    [Fact]
    public void GetDeliveredOrders_ReturnsOnlyDelivered()
    {
        var service = CreateService();
        var result = service.GetDeliveredOrders();
        Assert.All(result, d => Assert.True(d.Delivered));
    }

    [Fact]
    public void GetDeliveredOrders_ReturnsCorrectCount()
    {
        var service = CreateService();
        var result = service.GetDeliveredOrders();
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void GetDeliveredOrders_ReturnsEmpty_WhenNoneDelivered()
    {
        var service = new DeliveryService(new List<Delivery>
        {
            new Delivery("ORD001", "Alice Smith", 10, 2.5m, false)
        });
        var result = service.GetDeliveredOrders();
        Assert.Empty(result);
    }

    // --- GetPendingOrders ---

    [Fact]
    public void GetPendingOrders_ReturnsOnlyUndelivered()
    {
        var service = CreateService();
        var result = service.GetPendingOrders();
        Assert.All(result, d => Assert.False(d.Delivered));
    }

    [Fact]
    public void GetPendingOrders_ReturnsCorrectCount()
    {
        var service = CreateService();
        var result = service.GetPendingOrders();
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetPendingOrders_ReturnsEmpty_WhenAllDelivered()
    {
        var service = new DeliveryService(new List<Delivery>
        {
            new Delivery("ORD001", "Alice Smith", 10, 2.5m, true)
        });
        var result = service.GetPendingOrders();
        Assert.Empty(result);
    }

    // --- GetHeaviestPackage ---

    [Fact]
    public void GetHeaviestPackage_ReturnsCorrectOrder()
    {
        var service = CreateService();
        var result = service.GetHeaviestPackage();
        Assert.NotNull(result);
        Assert.Equal("ORD004", result.OrderId);
        Assert.Equal(15.0m, result.WeightKg);
    }

    [Fact]
    public void GetHeaviestPackage_Throws_WhenListIsEmpty()
    {
        var service = new DeliveryService(new List<Delivery>());
        Assert.Throws<InvalidOperationException>(() => service.GetHeaviestPackage());
    }

    // --- GetAvgDistance ---

    [Fact]
    public void GetAvgDistance_ReturnsCorrectAverage()
    {
        var service = CreateService();
        var result = service.GetAvgDistance();
        Assert.Equal(30.0, result); // (10+20+30+40+50) / 5
    }

    [Fact]
    public void GetAvgDistance_ReturnsZero_WhenListIsEmpty()
    {
        var service = new DeliveryService(new List<Delivery>());
        var result = service.GetAvgDistance();
        Assert.Equal(0, result);
    }
}