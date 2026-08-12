using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.inheritance
{
    internal class DeliveryCenter 
    {
        public string CenterName;
        private Shipment[] shipments;
        public int size { get; }
        public DeliveryCenter(int size)
        {
            this.size = size;
            shipments = new Shipment[size];
        }
        public Shipment this[int pos]
        {
            get
            {
                if (shipments != null)
                {
                    if (pos >= 0 && pos < shipments.Length)
                    {
                        for (int i = 0; i < shipments.Length; i++)
                            if (i == pos)
                            {
                                return shipments[i];
                            }

                    }
                }

                return default;

            }
            set
            {
                if (shipments != null)
                {
                    if (pos >= 0 && pos < shipments.Length)
                    {
                        for (int i = 0; i < shipments.Length; i++)
                            if (i == pos)
                            {
                                shipments[i] = value;

                            }

                    }

                }
            }
        }
        public Shipment this[string ttrackingcode]
        {
            get
            {
                if (shipments != null && ttrackingcode != null)
                {
                    for (int i = 0; i < shipments.Length; i++)
                        if (shipments[i].TrackingCode == ttrackingcode)
                        {
                            return shipments[i];
                        }
                }
                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int j = 0; j < shipments.Length; j++)
            {
                if (shipments[j] == null)
                {
                    shipments[j] = shipment;
                    return true;
                }

            }
            return false;
        }

        public bool RemoveShipment(string trackingcode)
        {
            for (int j = 0; j < shipments.Length; j++)
            {
                if (shipments[j] != null && shipments[j].TrackingCode == trackingcode)
                {
                    shipments[j] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if(shipments[i]!=null)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine();
                }
              
                
            }
        }
    }
}