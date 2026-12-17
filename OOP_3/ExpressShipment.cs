using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_3
{
    public class ExpressShipment : Shipment
    {
        //public ExpressShipment(string trackingCode)
        //    : base(trackingCode)
        //{
        //}
        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value > 0)
                {
                    extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;
    }
}
