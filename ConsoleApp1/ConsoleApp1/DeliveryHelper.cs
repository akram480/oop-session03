using assignment_oop;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class DeliveryHelper
    {
        Shipment_CLass shipment = new Shipment_CLass();
        public void PrintShipmentDetails(Shipment_CLass shipment)
        {
            shipment.PrintShipmentDetails(shipment);
            
        }
    }
}