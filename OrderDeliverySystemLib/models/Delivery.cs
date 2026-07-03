
namespace OrderDeliverySystemLib.models
{
    public class Delivery
    {
        public Delivery(string OrderId, string CustomerName, int DistanceKm, decimal WeightKg, bool Delivered)
        {
            this.OrderId = OrderId;
            this.WeightKg = Convert.ToDecimal(WeightKg);
            this.Delivered = Delivered;
            this.DistanceKm = DistanceKm;
            this.CustomerName = CustomerName;
        }

        public string OrderId { get; set; }
        public string CustomerName { get; set; }
        public int DistanceKm { get; set; }
        public decimal WeightKg { get; set; }
        public bool Delivered { get; set; }
    }
}
