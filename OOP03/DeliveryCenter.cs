using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    public class DeliveryCenter // الكلاس دا انا مش فاهمه خالص بس عملته من شات جي بي تي فا محتاج بس ريكور علي تليجرام يفهمني ليه عملناه وايه فايدة كل لاين فيه معلش 
    {
        public string CenterName { get; set; }
        public Driver Driver { get; set; } 
        private Shipment[] _shipments;
        private int _count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment[20];
            _count = 0;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_count >= 20) return false;
            _shipments[_count] = shipment;
            _count++;
            return true;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            if (Driver != null)
            {
                Console.WriteLine($"Driver : {Driver.FullName}");
            }
            Console.WriteLine();

            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine();
            }
        }
    }
}
