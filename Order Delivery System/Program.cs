using OrderDeliverySystemLib.models;

var data = new List<Delivery>()
{
    new Delivery("O1", "Alice", 5, (decimal)2.5, true),
    new Delivery("O2", "Bob", 12, (decimal)10, false),
    new Delivery("O3", "Charlie", 3, (decimal)1.2, true),
    new Delivery("O4", "Dave", 25, (decimal)20.0, false),
    new Delivery("O5", "Eve", 8, (decimal)5.5, true)
};
var service = new OrderDeliverySystemLib.services.DeliveryService(data);

Console.WriteLine("DELIVERED ORDERS");
var delivered = service.GetDeliveredOrders();
foreach(var  deliveredOrder in delivered)
{
    Console.WriteLine($"{deliveredOrder.OrderId} {deliveredOrder.CustomerName} {deliveredOrder.DistanceKm}km {deliveredOrder.WeightKg}kg");
}
Console.WriteLine("");

Console.WriteLine("PENDING ORDERS");
var pending = service.GetPendingOrders();
foreach (var pendingItem in pending)
{
    Console.WriteLine($"{pendingItem.OrderId} {pendingItem.CustomerName} {pendingItem.DistanceKm}km");
}
Console.WriteLine("");

Console.WriteLine("HEAVIEST PACKAGE");
var heavy = service.GetHeaviestPackage();
Console.WriteLine($"{heavy.OrderId} {heavy.CustomerName} {heavy.WeightKg}kg");
Console.WriteLine("");

Console.WriteLine("AVERAGE DISTANCE");
var avg = service.GetAvgDistance();
Console.WriteLine($"{avg}km");
Console.WriteLine("");

Console.WriteLine("");
Console.WriteLine("");