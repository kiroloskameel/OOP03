using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address) { }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine("------------------------------------------");
            base.PrintShipment();
        }
    }
}
