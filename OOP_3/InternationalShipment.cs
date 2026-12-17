using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_3
{
    public class InternationalShipment : Shipment
    {
        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        private string destinationCountry = string.Empty;
        private decimal customsFee = 0;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value > 0)
                {
                    customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;


        public virtual void GenerateCustomsReport()
        {
            //Console.WriteLine("Customs Report for International Shipment:");
            //Console.WriteLine($"Tracking Code: {TrackingCode}");
            //Console.WriteLine($"Destination Country: {DestinationCountry}");
            //Console.WriteLine($"Customs Fee: {CustomsFee:C}");
            PrintShipment();
        }
    }
}
