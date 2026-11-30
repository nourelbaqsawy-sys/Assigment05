using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment05.Smart_Delivery
{
    internal struct DelvieryCenter
    {
        internal int Count;
        private Shipmentcs[] _shipments;

        public DelvieryCenter()
        {
            _shipments = new Shipmentcs[10];
        }

        public Shipmentcs this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                    return _shipments[index];

                return default;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipmentcs this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i].TrackingCode.() == trackingCode)
                        return _shipments[i];
                }

                return default;
            }
        }

        public bool AddShipment(Shipmentcs shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (string.IsNullOrEmpty(_shipments[i].TrackingCode.ToString()))
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
    }
}
