using OrderDeliverySystemLib.models;

namespace OrderDeliverySystemLib.services
{
    public class DeliveryService
    {
        private IEnumerable<Delivery> _data;
        public DeliveryService(IEnumerable<Delivery> data)
        {
            this._data = data;
        }

        public List<Delivery> GetDeliveredOrders()
        {
            return _data.Where(a => a.Delivered).ToList();
        }

        public List<Delivery> GetPendingOrders()
        {
            return _data.Where(a => !a.Delivered).ToList();
        }

        public Delivery GetHeaviestPackage()
        {
            return _data.OrderByDescending(a => a.WeightKg).First();
        }

        public double GetAvgDistance()
        {
            if (!_data.Any()) return 0;
            return _data.Average(a => a.DistanceKm);
        }
    }
}
