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

            DelvieryCenter DC = new DelvieryCenter();
            
            Shipment shipment1 = new Shipment("123", 10, "Electronics", add1);
            Shipment shipment2 = new Shipment("456", 5, "Clothing", add2);

            DC.AddShipment(shipment1);
            DC.AddShipment(shipment2);

            for (int i = 0; i < 10; i++)
            {
                Shipment shipment = DC[i];
                if (!string.IsNullOrWhiteSpace(shipment.TrackingCode))
                {
                    Console.WriteLine($"Shipment {i + 1}:");
                    Console.WriteLine($"Tracking Code: {shipment.TrackingCode}");
                    Console.WriteLine($"Description: {shipment.Description}");
                    Console.WriteLine($"Weight: {shipment.Weight}");
                    Console.WriteLine($"Destination: {shipment.Destination}");
                    Console.WriteLine($"Estimated Cost: {shipment.EstimatedCost}");
                    Console.WriteLine();
                }
            }
        }
    }
}




