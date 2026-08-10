using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address) { }
    }
}
