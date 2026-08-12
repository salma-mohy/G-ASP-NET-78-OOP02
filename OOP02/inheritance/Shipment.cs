using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.inheritance
{
    public class Shipment
    {

        public Shipment()
        {

        }

        private decimal _DeliveryFee;
      
            public DeliveryAddress Destination { get; set; }
            public string _Description
            {
                get
                {
                    return field;
                }
                set
                {
                    if (value != null)
                        field = value;
                }
            }
            public decimal _Weight
            {
                get
                {
                    return field;
                }

                set
                {
                    if (value > 0)
                        field = value;
                }

            }
            public decimal DeliveryFee { get; private set; }
            public void UpdateDeliveryFee(decimal fee)
            {
                if (fee > 0)
                    DeliveryFee = fee;
            }
            public virtual decimal EstimatedCost => DeliveryFee + (_Weight * 5);
            public string TrackingCode { get; }

            public Shipment(string trackingCode)
            {
                if (!string.IsNullOrEmpty(trackingCode))
                {
                    TrackingCode = trackingCode;
                }
                else
                {
                    TrackingCode = "invalid";
                }
                _Description = "Unknown";
                _Weight = 1;
                DeliveryFee = 50;
                Destination = new DeliveryAddress();
            }
            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
            {
                if (!string.IsNullOrEmpty(trackingCode))
                {
                    TrackingCode = trackingCode;
                }
                else
                {
                    TrackingCode = "invalid";
                }
                DeliveryFee = deliveryfee;
                _Description = description;
                _Weight = weight;
                Destination = destination;
            }
            public void PrintShipment()
            {
                Console.WriteLine("Yout trackingcode is:" + TrackingCode + " " + "Your order weight is:" + _Weight + " " + " Your deliveryfees is:" + DeliveryFee + " " + "The estimated cost is:" + EstimatedCost);
            }
        }
    }
