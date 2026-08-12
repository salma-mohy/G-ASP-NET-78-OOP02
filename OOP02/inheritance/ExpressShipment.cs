using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.inheritance
{
    internal class ExpressShipment : Shipment
    {
        public decimal ExtraFee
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
        public override decimal EstimatedCost => DeliveryFee + (_Weight * 5) + ExtraFee;

        public ExpressShipment (string trackingCode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination , decimal extraFee):base( trackingCode, description, weight, deliveryfee, destination)
        {
            ExtraFee = extraFee;
        }


    }
}  
    

