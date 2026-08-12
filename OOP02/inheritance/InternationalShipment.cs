using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.inheritance
{
    internal class InternationalShipment : Shipment
    {
        public string DestinationCountry
        {
            get;
            set
            {
                if (!string.IsNullOrWhiteSpace(DestinationCountry))
                {
                    field = value;
                }
            }
        }
        public decimal CustomsFee
        {
            get;
            set
            {
                if (value <= 0)
                {
                    field = value;
                }
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (_Weight * 5) + CustomsFee;

        public InternationalShipment (string trackingCode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, decimal customfees , string destinationcountry) : base(trackingCode, description, weight, deliveryfee, destination)
        {
            CustomsFee = customfees;
            DestinationCountry = destinationcountry;
        }
    }
}
