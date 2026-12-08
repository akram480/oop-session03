using assignment_oop;
using System.Text.RegularExpressions;

namespace ConsoleApp1
{

    public class Delivery_Center
    {
        private Driver _driver;
        public Driver driver { get { return _driver; } set { _driver = value; } }
        private string CenterName;
        public string CENTERNAME
        {
            get
            {
                if ((this.CenterName != "") || (!string.IsNullOrWhiteSpace(this.CenterName)))
                {
                    return this.CenterName;
                }
                else
                {
                    string result = "please enter a vaild country destination";
                    return result;
                }
            }
            set
            {

                this.CenterName = value;

            }
        }
        private Shipment_CLass[] shipments = new Shipment_CLass[20];

        public Shipment_CLass this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                else
                {
                    Console.WriteLine("Invalid index value");
                    return null;
                }
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
                else
                {
                    Console.WriteLine("Invalid index value");
                }
            }
        }
        public Shipment_CLass this[string trackingcode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingcode) ||
                    !Regex.IsMatch(trackingcode, @"^[a-zA-Z0-9]+$"))
                {
                    Console.WriteLine("Invalid tracking code");
                    return null;
                }
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TRACKINGCODE == trackingcode)
                    {
                        Console.WriteLine("shipment found");
                        return shipments[i];

                    }
                    if (shipments[i].TRACKINGCODE != trackingcode)
                    {
                        Console.WriteLine("no matched tracking code");
                        return null;
                    }
                }

                Console.WriteLine("Shipment not found");
                return null;
            }
            set
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TRACKINGCODE == trackingcode)
                    {
                        shipments[i] = value;
                        shipments[i].PrintShipment();
                    }
                }

                Console.WriteLine("Shipment not found");
            }
        }
        public bool AddShipment(Shipment_CLass newShipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = newShipment;
                    newShipment.TRACKINGCODE = $"SH0{i + 1}";
                    return true;
                }
            }

            return false;
        }
        public bool RemoveShipment(string TrackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TRACKINGCODE == TrackingCode)
                {
                    // Shifts remaining shipments to the left
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    // Clear the last position
                    shipments[shipments.Length - 1] = null;

                    Console.WriteLine("Shipment removed successfully");

                    return true;
                }
            }

            return false;
        }
       
            public void PrintALLShipment()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                }
            }
        }
    }
}
