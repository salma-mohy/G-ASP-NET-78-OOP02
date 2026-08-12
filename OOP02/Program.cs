using OOP02.inheritance;

namespace OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter d1 = new DeliveryCenter(20);
            Console.WriteLine("enter the center name");
            string CenterName = Console.ReadLine() ?? "";
            d1.CenterName = CenterName;
            Console.WriteLine("enter Standard shipment data");
            Console.Write("Tracking Code: ");
            string TrackingCode = Console.ReadLine() ?? "";
            Console.Write("Description: ");
            string _Description = Console.ReadLine() ?? "";
            Console.Write("Weight: ");
            decimal _Weight;
            decimal.TryParse(Console.ReadLine(), out _Weight);
            Console.Write("Delivery Fee: ");
            decimal _DeliveryFee;
            decimal.TryParse(Console.ReadLine(), out _DeliveryFee);
            StandardShipment standard = new StandardShipment(TrackingCode, _Description, _Weight, _DeliveryFee, new DeliveryAddress());
            Console.WriteLine("enter Express shipment data");
            Console.Write("Tracking Code: ");
            string exTrackingCode = Console.ReadLine() ?? "";
            Console.Write("Description: ");
            string exDescription = Console.ReadLine() ?? "";
            Console.Write("Weight: ");
            decimal exWeight;
            decimal.TryParse(Console.ReadLine(), out exWeight);
            Console.Write("Delivery Fee: ");
            decimal exDeliveryFee;
            decimal.TryParse(Console.ReadLine(), out exDeliveryFee);
            Console.Write("Extra Fee: ");
            decimal exExtrafees;
            decimal.TryParse(Console.ReadLine(), out exExtrafees);
            ExpressShipment express = new ExpressShipment(exTrackingCode, exDescription, exWeight, exDeliveryFee, new DeliveryAddress(), exExtrafees);
            Console.WriteLine("enter International shipment data");
            Console.Write("Tracking Code: ");
            string intTrackingCode = Console.ReadLine() ?? "";
            Console.Write("Description: ");
            string intDescription = Console.ReadLine() ?? "";
            Console.Write("Weight: ");
            decimal intWeight;
            decimal.TryParse(Console.ReadLine(), out intWeight);
            Console.Write("Delivery Fee: ");
            decimal intDeliveryFee;
            decimal.TryParse(Console.ReadLine(), out intDeliveryFee);
            Console.Write("Custom Fee: ");
            decimal intcustomfee;
            decimal.TryParse(Console.ReadLine(), out intcustomfee);
            Console.WriteLine("Enter your DestinationCountry");
            string intcountry = Console.ReadLine() ?? "";
            InternationalShipment international = new InternationalShipment(intTrackingCode, intDescription, intWeight, intDeliveryFee, new DeliveryAddress(), intcustomfee , intcountry);
            d1.AddShipment(international);
            d1.AddShipment(express);
            d1.AddShipment(standard);
            Console.WriteLine("Shipments added successfully!");
            d1.PrintAllShipments();
            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment foundShipment = d1[searchCode];
            if (foundShipment.TrackingCode != null)
            {
                Console.WriteLine("Shipment found:" + foundShipment.TrackingCode);
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }
            Console.Write("Enter a tracking code to remove its shipment: ");
            string removed = Console.ReadLine() ?? "";
            bool isremoved = d1.RemoveShipment(removed);
            if (isremoved)
            {
                Console.WriteLine("Shipment Removed Successfully");
            }
            else
            {
                Console.WriteLine("Shipment not found to remove.");
            }
            d1.PrintAllShipments();



























































           
        }
    }
}
