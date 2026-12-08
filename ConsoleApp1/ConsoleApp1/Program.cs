using assignment_oop;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Driver driver = new Driver();
           
            Delivery_Center Dc = new Delivery_Center();
           Shipment_CLass sc=new Shipment_CLass();
            standard_shipment ss = new standard_shipment();
            ExpressShipment es = new ExpressShipment();
            InternationalShipment Is = new InternationalShipment();
            DeliveryAddress da = new DeliveryAddress();
            Dc.driver = new Driver();
            Dc.driver.FULLNAME = "akram";
            Dc.driver.DRIVER_ID = "a12";
            Dc.driver.PHONENUMBER = "01910182081";
            Console.WriteLine("Driver name:" + Dc.driver.FULLNAME);
            Console.WriteLine("enter center name");
            string CenterName = Console.ReadLine();
            Dc.CENTERNAME = CenterName;
            string TrackingCode;
            string Description;
            int Weight;
            int DeliveryFees;
            string city;
            string street;
            int BulidingNumber;
            string country;
            int ExtraWeight=22;
   
            Console.WriteLine($"enter Description of Standard shipment ");
            Description = Console.ReadLine();
            ss.DESCRIPTION = Description;
            Console.WriteLine($"enter Weight of shipment ");
            Weight = int.Parse(Console.ReadLine());
            ss.WEIGHT = Weight;
            Console.WriteLine($"enter city of shipment ");
            city = Console.ReadLine();
            da.CITY = city;
            Console.WriteLine($"enter street of shipment ");
            street = Console.ReadLine();
            da.STREET = street;
            Console.WriteLine($"enter building number of shipment ");
            BulidingNumber = int.Parse(Console.ReadLine());
            da.BN = BulidingNumber;

            Dc.AddShipment(ss);
            Console.WriteLine($"enter Description of Express shipment ");
            Description = Console.ReadLine();
            es.DESCRIPTION = Description;
            Console.WriteLine($"enter Weight of shipment ");
            Weight = int.Parse(Console.ReadLine());
            es.WEIGHT = Weight;
            Console.WriteLine($"enter city of shipment ");
            city = Console.ReadLine();
            da.CITY = city;
            Console.WriteLine($"enter street of shipment ");
            street = Console.ReadLine();
            da.STREET = street;
            Console.WriteLine($"enter building number of shipment ");
            BulidingNumber = int.Parse(Console.ReadLine());
            da.BN = BulidingNumber;

            Dc.AddShipment(es);
            Console.WriteLine($"enter Description of International shipment ");
            Description = Console.ReadLine();
            Is.DESCRIPTION = Description;
            Console.WriteLine($"enter Weight of shipment ");
            Weight = int.Parse(Console.ReadLine());
            Is.WEIGHT = Weight;
            Console.WriteLine("enter country of shipment");
            country = Console.ReadLine();
            Is.DESTINATIONCOUNTRY = country;

            Console.WriteLine($"enter city of shipment ");
            city = Console.ReadLine();
            da.CITY = city;
            Console.WriteLine($"enter street of shipment ");
            street = Console.ReadLine();
            da.STREET = street;
            Console.WriteLine($"enter building number of shipment ");
            BulidingNumber = int.Parse(Console.ReadLine());
            da.BN = BulidingNumber;

            DeliveryHelper DH=new DeliveryHelper();
            //Dc.AddShipment(ss);
            //Dc.AddShipment(es);
            Dc.AddShipment(Is);
           
        
            Dc.PrintALLShipment();
            DH.PrintShipmentDetails(sc);
            Shipment_CLass.UpdateWeight(Weight);
           Shipment_CLass.UpdateWeight(Weight, ExtraWeight);
            //Shipment_CLass ShipmentResult = Dc[];
            //Shipment_CLass ShipmentResultByTC = Dc[TrackingCode]
            //ss.PrintShipment();
            //es.PrintShipment();
            //Is.PrintShipment();
            //Console.WriteLine($"enter tracking code of removed shipment");
            //TrackingCode = Console.ReadLine();
            //Shipment_CLass ShipmentSearchByTC = Dc[TrackingCode];
            //ss.PrintShipment();

            //Dc.RemoveShipment(TrackingCode);
            //if (TrackingCode == "SH01")
            //{
            //    es.PrintShipment();
            //    Is.PrintShipment();
            //}
            //else if (TrackingCode == "SH02")
            //{
            //    ss.PrintShipment();
            //    Is.PrintShipment();
            //}
            //else
            //{
            //    ss.PrintShipment();
            //    es.PrintShipment();
            //}
            //Dc.PrintALLShipment();
        }
    }
}


//A sealed method is an overridden method that prevents further overriding  by future child classes.
//  A sealed method cannot be overridden because the sealed keyword prevents derived classes from overriding its implementation.