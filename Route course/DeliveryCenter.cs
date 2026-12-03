using static Route_course.Program;

namespace Route_course
{
    internal partial class Program
    {
        public class DeliveryCenter
        {
            private Shipment[] shipments;

            public DeliveryCenter()
            {
                shipments = new Shipment[20];
            }

            public Shipment this[int index]
            {
                get
                {
                    if (shipments != null &&
                        index >= 0 && index < shipments.Length)
                        return shipments[index];

                    return default;
                }

                set
                {
                    if (shipments != null &&
                        index >= 0 && index < shipments.Length)
                        shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    if (shipments != null)
                    {
                        for (int i = 0; i < shipments.Length; i++)
                        {
                            if (shipments[i].TrackingCode == trackingCode)
                                return shipments[i];
                        }
                    }

                    return default;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipments == null)
                    shipments = new Shipment[10];

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (string.IsNullOrEmpty(shipments[i].TrackingCode))
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }

            public bool RemoveShipment(string trackingCode)
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return false;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        shipments[i] = null;
                        return true;
                    }
                }

                return false;
            }


            public void PrintAllShipments()
            {
                Console.WriteLine("==========================================");
                Console.WriteLine($"Delivery Center: {CenterName}");
                Console.WriteLine("==========================================");

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null)
                    {
                        shipments[i].PrintShipment();
                        Console.WriteLine("==========================================");
                    }
                }
            }

            public string CenterName { get; set; }

            public DeliveryCenter(string centerName)
            {
                CenterName = centerName;
            }
        }
    }
}
