using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_3
{
    public class StandardShipment : Shipment
    {
        //public StandardShipment(string trackingCode)
        //    : base(trackingCode)
        //{
        //}

        public StandardShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("Standard Shipment");
        }
        public override decimal EstimatedCost => base.EstimatedCost; 
    }
}
