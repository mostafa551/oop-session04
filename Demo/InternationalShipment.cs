namespace Demo
{
    internal class InternationalShipment : Shipment, IInsurable
    {
        private string destinationCountry = "";
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
                else
                    throw new ArgumentException(
                        "Destination country cannot be empty.");
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    throw new ArgumentOutOfRangeException(
                        nameof(CustomsFee),
                        "Customs fee cannot be negative.");
            }
        }

        public override decimal EstimatedCost
        {
            get { return BaseEstimatedCost + CustomsFee; }
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            PrintCommonShipment();
            Console.WriteLine($"Country       : {DestinationCountry}");
            Console.WriteLine($"Customs Fee   : {CustomsFee}");
        }

        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            // International shipments insure for 12% of their estimated cost.
            return EstimatedCost * 0.12m;
        }
    }
}