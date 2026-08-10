using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, address, destinationCountry, customsFee) { }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[Sealed] Priority Customs Report finalized for {DestinationCountry}.");
        }
    }
}
