using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
            Console.WriteLine($"{shipment.GetType().Name} Printed Successfully.");
            Console.WriteLine();
        }
    }
}
