using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment05.Smart_Delivery
{
    internal struct Shipmentcs
    {

        private int trackingcode;
        public int TrackingCode { get { return trackingcode; }  set;}

        private string description;
        public string Description 
        { 
            get
            { return description; } 
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                     description = value;
            }
        }

        private int _weight;
        public int Weight
        {
            get{ return _weight; } set
            {
                if (_weight > 0)
                {
                    _weight = value;
                }
            }
        }

        private double deliveryfee;
        public double Deliveryfee { get; private set { if (deliveryfee > 0) { deliveryfee = value; } }}

        public DeliveryAddress Destination { get; set;}

        public double EstimatedCost
        {
            get
            {
                return deliveryfee + _weight * 5;
            }
        }

        public Shipmentcs (int tracking_code)
        {
            trackingcode = tracking_code;
            Weight = 1;
            Description = "Unknown";
            Destination = new DeliveryAddress("unknown", "unknown", 0);
            Deliveryfee = 50;
        }

        public Shipmentcs (int tracking_code , int weight , string description , DeliveryAddress deliveryAddress )
        {
            trackingcode = tracking_code;
            _weight = weight;
            Description = description;
            this.Destination = deliveryAddress;
            deliveryfee = 50;
        }

        public void Printallinfo ()
        {
            Console.WriteLine($"tracking code: {TrackingCode},weight:{Weight}, description:{Description},destination:{Destination}, estimated fee : {EstimatedCost}");
        }

        public double Updatefee (double deliveryfee)
        {
            if (Deliveryfee > 0)
            {
                return Deliveryfee = deliveryfee;
            }
            else
                return Deliveryfee;
        }


    }
}
