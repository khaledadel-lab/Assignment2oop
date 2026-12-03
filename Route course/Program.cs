using System.Globalization;
using System.Linq.Expressions;
using System.Text;

namespace Route_course
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
           

            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment " + (i + 1) + " Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, building);

                Shipment shipment = new Shipment(code, description, weight, fee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }

            Console.WriteLine("--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine("--------------------");
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment found = center[searchCode];

            if (!string.IsNullOrEmpty(found.TrackingCode))
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("--- Struct Copy Test ---");

            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            DeliveryAddress copied = original;

            copied.City = "Giza";
            copied.Street = "Makram Ebeid Street";
            copied.BuildingNumber = 20;

            Console.WriteLine("Original Address: " +
                original.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                copied.GetFullAddress());
        }
    }
}
