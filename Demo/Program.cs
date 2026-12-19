namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //======Part 01 — Theoretical Questions=====

            //====Q1====
            // 
            //a) process of hiding some implementations details and showing only the important features
            //   
            //
            //b) because it reduces complexity, improves maintainability, enhance the security of code and promotes flexibility of the code.
            //   
            //
            //====Q2====
            //
            //a) An abstract class is a class that cannot be instantiated directly. It is designed to be inherited by other classes.
            //   An interface defines a contract that a class must follow. it has also public contract by default
            //
            //b) we choose interface when we need define contract with different other unrelated classes to implement feature without forcing them to inherit all unneeded flow and relations.
            //   
            //
            //c) Multiple Abstract Classes: No, as class can inherit from one class only.
            //   Multiple Interfaces: Yes. as class take from multiple interfaces to implement different features.

            //======Part 02 — Practical Questions=====

            //==Validations==

            int ReadPositiveInt(string prompt)
            {
                int value;
                bool isValid;

                do
                {
                    Console.Write(prompt);
                    isValid =
                        int.TryParse(Console.ReadLine(), out value) &&
                        value > 0;

                    if (!isValid)
                        Console.WriteLine("Enter a whole number greater than 0.");
                }
                while (!isValid);

                return value;
            }

            decimal ReadPositiveDecimal(string prompt)
            {
                decimal value;
                bool isValid;

                do
                {
                    Console.Write(prompt);
                    isValid =
                        decimal.TryParse(Console.ReadLine(), out value) &&
                        value > 0;

                    if (!isValid)
                        Console.WriteLine("Enter a number greater than 0.");
                }
                while (!isValid);

                return value;
            }

            decimal ReadNonNegativeDecimal(string prompt)
            {
                decimal value;
                bool isValid;

                do
                {
                    Console.Write(prompt);
                    isValid =
                        decimal.TryParse(Console.ReadLine(), out value) &&
                        value >= 0;

                    if (!isValid)
                        Console.WriteLine("Enter a number that is 0 or greater.");
                }
                while (!isValid);

                return value;
            }

            // 
            int driverId = ReadPositiveInt("Enter Driver ID: ");

            Console.Write("Enter Driver Full Name: ");
            string driverName = Console.ReadLine() ?? "";

            Console.Write("Enter Driver Phone Number: ");
            string driverPhoneNumber = Console.ReadLine() ?? "";

            Driver driver = new Driver(driverId, driverName, driverPhoneNumber);


            // 1. Create Delivery Center and assign its independently created driver

            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine() ?? "";

            DeliveryCenter center = new DeliveryCenter(centerName);
            center.Driver = driver;




            (string, string, decimal, decimal, DeliveryAddress)
                ReadCommonData()
            {
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                decimal weight = ReadPositiveDecimal("Weight: ");

                decimal deliveryFee =
                    ReadPositiveDecimal("Delivery Fee: ");

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                int buildingNumber =
                    ReadPositiveInt("Building Number: ");

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                return (
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );
            }


            // 2. Standard Shipment

            Console.WriteLine("\n===== STANDARD SHIPMENT =====");

            var standardData = ReadCommonData();

            StandardShipment standard = new StandardShipment(
                standardData.Item1,
                standardData.Item2,
                standardData.Item3,
                standardData.Item4,
                standardData.Item5
            );


            // 3. Express Shipment

            Console.WriteLine("\n===== EXPRESS SHIPMENT =====");

            var expressData = ReadCommonData();

            decimal extraFee =
                ReadNonNegativeDecimal("Extra Fee: ");

            ExpressShipment express = new ExpressShipment(
                expressData.Item1,
                expressData.Item2,
                expressData.Item3,
                expressData.Item4,
                expressData.Item5,
                extraFee
            );


            // 4. International Shipment

            Console.WriteLine("\n===== INTERNATIONAL SHIPMENT =====");

            var internationalData = ReadCommonData();

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            decimal customsFee =
                ReadNonNegativeDecimal("Customs Fee: ");

            InternationalShipment international =
                new InternationalShipment(
                    internationalData.Item1,
                    internationalData.Item2,
                    internationalData.Item3,
                    internationalData.Item4,
                    internationalData.Item5,
                    country,
                    customsFee
                );

            standard.UpdateWeight(standard.Weight + 1m);
            express.UpdateWeight(express.Weight, 0.5m);

            CompletedShipment completed = new CompletedShipment(
                "COMP-001",
                "Completed shipment",
                1m,
                50m,
                standardData.Item5
            );

            PriorityInternationalShipment priorityInternational =
                new PriorityInternationalShipment(
                    internationalData.Item1 + "-PRIORITY",
                    internationalData.Item2,
                    internationalData.Item3,
                    internationalData.Item4,
                    internationalData.Item5,
                    country,
                    customsFee
                );


            // 5. Add Shipments

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // 6. Print All Shipments

            center.PrintAllShipments();

            // Print statuses for every shipment currently stored in the center.
            center.PrintTrackingStatuses();

            // Report the insurance cost for each concrete shipment.
            Console.WriteLine("\n===== INSURANCE COSTS =====");
            Console.Write("Standard Shipment Insurance: ");
            DeliveryReport.PrintInsurance(standard);
            Console.Write("Express Shipment Insurance: ");
            DeliveryReport.PrintInsurance(express);
            Console.Write("International Shipment Insurance: ");
            DeliveryReport.PrintInsurance(international);

            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            Shipment[] mixedShipments =
            {
                standard,
                express,
                international,
                completed,
                priorityInternational
            };

            // Interface arrays demonstrate polymorphism without depending on Shipment.
            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\n===== MIXED SHIPMENT ARRAY =====");
            foreach (Shipment shipment in mixedShipments)
            {
                shipment.PrintShipment();
            }

            Console.WriteLine("\n===== TRACKING STATUS =====");
            foreach (ITrackable shipment in trackableShipments)
            {
                DeliveryReport.PrintShipment(shipment);
            }

            Console.WriteLine("\n===== INSURANCE =====");
            foreach (IInsurable shipment in insurableShipments)
            {
                string shipmentType =
                    shipment.GetType().Name.Replace("Shipment", " Shipment");
                Console.Write($"{shipmentType} Insurance: ");
                DeliveryReport.PrintInsurance(shipment);
            }

            Console.WriteLine("\n===== PRIORITY CUSTOMS REPORT =====");
            priorityInternational.GenerateCustomsReport();


            // 7. Search Using String Indexer

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // 8. Remove Shipment

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment removed successfully!");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // 9. Print Remaining Shipments

            center.PrintAllShipments();

        }
    }
}
