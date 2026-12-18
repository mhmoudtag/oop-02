
using System;

namespace OOP_02
{
    internal struct DeliveryAddress
    {
        public string _city { get; set; }
        public string _street { get; set; }
        public int _buildnumber { get; set; }

        public DeliveryAddress(string city, string street, int buildnumber)
        {
            _city = city;
            _street = street;
            _buildnumber = buildnumber;
        }

        public string GetFullAddress()
        {
            return $"Street: {_street}, Building: {_buildnumber}, City: {_city}";
        }
    }

    internal class Shipment
    {
        private string trackingcode;
        private string description;
        private decimal weight;
        private decimal deliveryfee;

        public string TrackingCode
        {
            get { return trackingcode; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Invalid tracking code");
                    return;
                }
                trackingcode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Invalid description");
                    return;
                }
                description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Invalid weight");
                    return;
                }
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryfee; }
            private set
            {
                if (value < 0)
                {
                    Console.WriteLine("Invalid delivery fee");
                    return;
                }
                deliveryfee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + Weight * 5;
            }
        }

        public Shipment(string trackingcode)
        {
            TrackingCode = trackingcode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }

        public Shipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
        {
            TrackingCode = trackingcode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryfee;
            Destination = destination;
        }

        public decimal UpdateDeliveryFee(decimal NewFee)
        {
            if (NewFee < 0)
            {
                Console.WriteLine("Invalid delivery fee");
                return DeliveryFee;
            }

            DeliveryFee = NewFee;
            return DeliveryFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }

    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
            : base(trackingcode, description, weight, deliveryfee, destination)
        {

        }
    }

    internal class ExpressShipment : Shipment
    {
        private decimal extrafee;

        public ExpressShipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, decimal extrafee)
            : base(trackingcode, description, weight, deliveryfee, destination)
        {
            ExtraFee = extrafee;
        }

        public decimal ExtraFee
        {
            get { return extrafee; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Invalid extra fee.");
                    return;
                }
                extrafee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }
    }

    internal class InternationalShipment : Shipment
    {
        private string _destinationcountry;
        private decimal _customsfee;

        public InternationalShipment(string trackingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingcode, description, weight, deliveryfee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public string DestinationCountry
        {
            get { return _destinationcountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Invalid destination country.");
                    return;
                }
                _destinationcountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return _customsfee; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Invalid customs fee.");
                    return;
                }
                _customsfee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
    }

    internal class DeliveryCenter
    {
        private string _centername;
        private Shipment[] shipments = new Shipment[20];

        public string CenterName
        {
            get { return _centername; }
            set { _centername = value; }
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                        return shipment;
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Shipment {i + 1}");

                    shipments[i].PrintShipment();

                    if (shipments[i] is ExpressShipment)
                    {
                        ExpressShipment express = (ExpressShipment)shipments[i];
                        Console.WriteLine($"Extra Fee: {express.ExtraFee}");
                    }

                    if (shipments[i] is InternationalShipment)
                    {
                        InternationalShipment international = (InternationalShipment)shipments[i];
                        Console.WriteLine($"Destination Country: {international.DestinationCountry}");
                        Console.WriteLine($"Customs Fee: {international.CustomsFee}");
                    }
                }
            }
        }
    }

    internal class Program
    {
        static void Main()
        {
            #region Part 01 : Theoretical Questions

            #region Q1) a) What is the difference between a class and a struct?

            // class is a reference type
            // struct is a value type

            #endregion

            #region Q1) b) Why are classes more suitable than structs for large applications?

            // Because classes can be inherited, while structs cannot.

            #endregion

            #region Q2) a) Which class is the parent class?

            // The parent class is Shipment

            #endregion

            #region Q2) b) Which class is the child class?

            // The child classes are StandardShipment, ExpressShipment and InternationalShipment

            #endregion

            #region Q2) c) What members are inherited by ExpressShipment?

            // ExpressShipment inherits all the members of Shipment class.

            #endregion

            #region Q2) d) Why is inheritance better than duplicating the same code in multiple classes?

            // Because inheritance allows for code reusability and reduces redundancy.

            #endregion

            #endregion

            #region Part 02 : Practical

            // Create a DeliveryCenter

            DeliveryCenter delicenter = new DeliveryCenter();

            Console.Write("Enter center name: ");
            delicenter.CenterName = Console.ReadLine();

            #region Standard Shipment

            Console.WriteLine("--- Standard Shipment ---");

            Console.Write("Enter Tracking Code: ");
            string trackingcode = Console.ReadLine();

            Console.Write("Enter Description: ");
            string description = Console.ReadLine();

            Console.Write("Enter Weight: ");
            decimal.TryParse(Console.ReadLine(), out decimal weight);

            Console.Write("Enter Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal deliveryFee);

            Console.Write("Enter City: ");
            string city = Console.ReadLine();

            Console.Write("Enter Street: ");
            string street = Console.ReadLine();

            Console.Write("Enter Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingnumber);

            DeliveryAddress deliveryaddress = new DeliveryAddress(city, street, buildingnumber);

            StandardShipment standship = new StandardShipment(trackingcode, description, weight, deliveryFee, deliveryaddress);

            #endregion

            #region Express Shipment

            Console.WriteLine("--- Express Shipment ---");

            Console.Write("Enter Tracking Code: ");
            string trackingcode1 = Console.ReadLine();

            Console.Write("Enter Description: ");
            string description1 = Console.ReadLine();

            Console.Write("Enter Weight: ");
            decimal.TryParse(Console.ReadLine(), out decimal weight1);

            Console.Write("Enter Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal deliveryFee1);

            Console.Write("Enter Extra Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal expressFee);

            Console.Write("Enter City: ");
            string city1 = Console.ReadLine();

            Console.Write("Enter Street: ");
            string street1 = Console.ReadLine();

            Console.Write("Enter Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingnumber1);

            DeliveryAddress deliveryaddress1 = new DeliveryAddress(city1, street1, buildingnumber1);

            ExpressShipment expressship = new ExpressShipment(trackingcode1, description1, weight1, deliveryFee1, deliveryaddress1, expressFee);

            #endregion

            #region International Shipment

            Console.WriteLine("--- International Shipment ---");

            Console.Write("Enter Tracking Code: ");
            string trackingcode2 = Console.ReadLine();

            Console.Write("Enter Description: ");
            string description2 = Console.ReadLine();

            Console.Write("Enter Weight: ");
            decimal.TryParse(Console.ReadLine(), out decimal weight2);

            Console.Write("Enter Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal deliveryFee2);

            Console.Write("Enter Destination Country: ");
            string descountry = Console.ReadLine();

            Console.Write("Enter Customs Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal customsFee);

            Console.Write("Enter City: ");
            string city2 = Console.ReadLine();

            Console.Write("Enter Street: ");
            string street2 = Console.ReadLine();

            Console.Write("Enter Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingnumber2);

            DeliveryAddress deliveryaddress2 = new DeliveryAddress(city2, street2, buildingnumber2);

            InternationalShipment intship = new InternationalShipment(trackingcode2, description2, weight2, deliveryFee2, deliveryaddress2, descountry, customsFee);

            #endregion

            #region Add Shipments

            delicenter.AddShipment(standship);
            delicenter.AddShipment(expressship);
            delicenter.AddShipment(intship);

            #endregion

            #region Print All Shipments

            delicenter.PrintAllShipments();

            #endregion

            #region Search Shipment

            Console.Write("Enter Tracking Code to Search: ");
            string searchTrackingCode = Console.ReadLine();

            Shipment shipment = delicenter[searchTrackingCode];

            if (shipment != null)
            {
                shipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            #endregion

            #region Remove Shipment

            Console.Write("Enter Tracking Code to Remove: ");
            string removeTrackingCode = Console.ReadLine();

            bool removed = delicenter.RemoveShipment(removeTrackingCode);

            if (removed)
            {
                Console.WriteLine("Shipment removed.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            #endregion

            #region Print Remaining Shipments

            delicenter.PrintAllShipments();

            #endregion

            #endregion
        }
    }
}


