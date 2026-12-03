using System.Globalization;
using System.Linq.Expressions;
using System.Text;

namespace Route_course
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //a) What is the difference between a class and a struct?
            /*  A class is a reference type (stored on the Heap) supports inheritance and can be null.
                A struct is a value type (stored on the Stack) does not support inheritance and copies the entire data when assigned.*/

            //b) Why are classes more suitable than structs for large applications? 
            /*  Passing large objects only copies a memory reference instead of duplicating data which improves performance.
              Classes support inheritance and polymorphism making large codebases easier to organize and scale*/
            #endregion

            #region Question2
            /* a) Parent class: Shipment

               b) Child class: ExpressShipment

               c) Inherited members: TrackingCode (along with default Object methods).

               d) Why inheritance is better than duplicating code:

               Reusability: Write shared code once instead of repeating it.

               Easy Maintenance: Updating or fixing a bug in the parent class automatically updates all child classes*/
            #endregion

            #region Question3

            Console.WriteLine("Enter Delivery Center Name:");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);

            for (int i = 0; i < 3; i++)
            {
                if (i == 0)
                    Console.WriteLine("\nEnter Standard Shipment Data:");
                else if (i == 1)
                    Console.WriteLine("\nEnter Express Shipment Data:");
                else
                    Console.WriteLine("\nEnter International Shipment Data:");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                decimal weight = decimal.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, building);

                Shipment shipment;

                if (i == 0)
                {
                    shipment = new StandardShipment(code, description, weight, fee, address);
                }
                else if (i == 1)
                {
                    Console.Write("Extra Fee: ");
                    decimal extraFee = decimal.Parse(Console.ReadLine());
                    shipment = new ExpressShipment(code, description, weight, fee, address, extraFee);
                }
                else
                {
                    Console.Write("Destination Country: ");
                    string country = Console.ReadLine();

                    Console.Write("Customs Fee: ");
                    decimal customsFee = decimal.Parse(Console.ReadLine());
                    shipment = new InternationalShipment(code, description, weight, fee, address, country, customsFee);
                }

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment Added Successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }

            center.PrintAllShipments();

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\nEnter Tracking Code to Remove:");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("==========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("==========================================");
            for (int i = 0; i < 20; i++)
            {
                if (center[i] != null)
                {
                    Console.WriteLine($"Tracking Code: {center[i].TrackingCode}");
                }
            }
            #endregion
        }
    }
}
