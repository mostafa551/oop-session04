namespace Demo
{
    internal class StandardShipment : Shipment, IInsurable
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return BaseEstimatedCost; }
        }

        public override void PrintShipment()
        {
            PrintCommonShipment();
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public decimal CalculateInsurance()
        {
            // Standard shipments insure for 5% of their estimated cost.
            return EstimatedCost * 0.05m;
        }
    }
}