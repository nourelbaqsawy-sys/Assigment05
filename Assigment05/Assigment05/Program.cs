using Assigment05.Smart_Delivery;

namespace Assigment05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1
            // the delivery var will stay the same while the new copy when modified will change because struct is a value type 
            // the coustemer var is pionting to a refrance in the heap becuase its class so making a new copy var and modifiy the object will make the orignal customer var change too becuase its a refrnace type



            //Q2
            // From encapsulation prespective not all the fileds be public it must be privte or protected having get and set methods and public properties  to ensure the securtiy of the code  
            // it improves it as it ensure the secutiy of the code and no outer user can get to the data easily

            //Practical
            //P1
            DeliveryAddress add1 = new DeliveryAddress("Cairo","zamalek",15);
            Console.Write("Address 1 :");
            add1.GetFullAddress();
            DeliveryAddress add2 = new DeliveryAddress();
            add2 = add1;
            Console.Write("Address 2 :");
            add2.GetFullAddress();
            add2.City = "Alex";
            add2.Street = "Fouad Street";
            add2.BuildingNumber = 18;
            Console.Write("Address 2 after modifing :");
            add2.GetFullAddress();

            Console.WriteLine("=======================================");

            //

            Shipmentcs ship1 = new Shipmentcs(155,65,"Glass",add2);
            ship1.Printallinfo();

    

            DelvieryCenter center = new DelvieryCenter();

            
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter data for shipment {i}");

                Console.Write("Tracking code: ");
                int trackingCode = int.Parse(Console.ReadLine()!);

                Console.Write("Weight: ");
                int weight = int.Parse(Console.ReadLine()!);

                Console.Write("Description: ");
                string description = Console.ReadLine()!;

                Console.Write("City: ");
                string city = Console.ReadLine()!;

                Console.Write("Street: ");
                string street = Console.ReadLine()!;

                Console.Write("Building number: ");
                int buildingNumber = int.Parse(Console.ReadLine()!);

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                Shipmentcs shipment =
                    new Shipmentcs(
                        trackingCode,
                        weight,
                        description,
                        address);

                center.AddShipment(shipment);

                Console.WriteLine();
            }

         
            Console.WriteLine("All shipments:");

            for (int i = 0; i < center.Count; i++)
            {
                Shipmentcs shipment = center[i];

                shipment.Printallinfo();
                shipment.Destination.GetFullAddress();
                Console.WriteLine();
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine()!;

            Shipmentcs? foundShipment = center[searchCode];

            if (foundShipment.HasValue)
            {
                Console.WriteLine("Shipment found:");

                Shipmentcs shipment = foundShipment.Value;
                shipment.Printallinfo();
                shipment.Destination.GetFullAddress();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine();
            Console.WriteLine("DeliveryAddress struct copy demonstration:");

            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Zamalek", 15);

            DeliveryAddress address2 = address1;

            address2.City = "Alexandria";
            address2.Street = "Fouad Street";
            address2.BuildingNumber = 18;

            Console.WriteLine("Original address:");
            address1.GetFullAddress();

            Console.WriteLine("Copied and modified address:");
            address2.GetFullAddress();
        }
    }
}




