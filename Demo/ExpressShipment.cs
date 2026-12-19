namespace Demo
{
    internal class ExpressShipment : Shipment, IInsurable
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
                else
                    throw new ArgumentOutOfRangeException(
                        nameof(ExtraFee),
                        "Extra fee cannot be negative.");
            }
        }

        public override decimal EstimatedCost
        {
            get { return BaseEstimatedCost + ExtraFee; }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            PrintCommonShipment();
            Console.WriteLine($"Extra Fee     : {ExtraFee}");
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            // Express shipments insure for 8% of their estimated cost.
            return EstimatedCost * 0.08m;
        }
    }
}