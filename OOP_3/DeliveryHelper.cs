using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_3
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if(shipment != null)
            {
                shipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
        }
    }
}
