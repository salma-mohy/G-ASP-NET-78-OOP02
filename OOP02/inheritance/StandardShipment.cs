using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.inheritance
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment( string trackingcode , string description , decimal weight , decimal deliveryfee , DeliveryAddress destination ) : base(trackingcode,description, weight, deliveryfee,destination)
        {

        }

    }
}
