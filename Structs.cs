using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace ConsoleApp2
{

    public struct DeliveryAddress
    {
         string City;
         string Street;
         int BuildingNumber;

        public string City_
        {
            get => City;
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    City = value;
                }
                else
                {
                    Console.WriteLine("City cannot be null or empty.");
                }
            }
        }

        public string Street_
        {
            get => Street;
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    Street = value;
                }
                else
                {
                    Console.WriteLine("Street cannot be null or empty.");
                }
            }
        }
        public int BuildingNumber_
        {
            get => BuildingNumber;
            set
            {
                if (value > 0)
                {
                    BuildingNumber = value;
                }
                else
                {
                    Console.WriteLine("Building number must be a positive integer.");
                }
                ;
            }
        }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $" {BuildingNumber} {Street}, {City}";
        }
    }

    public struct Shipment
    {
        private string Description;
        private double Weight;
        private string TrackingCode;
        private decimal DeliveryFee;
        public string Destination;

        public Shipment(string description, double weight, string trackingCode, decimal deliveryFee, DeliveryAddress destination)
        {
            this.TrackingCode = "";
            this.Description = "Unknown";
            this.Weight = 1;
            this.DeliveryFee = 50;

            Description = description;
            Weight = weight;
            TrackingCode = trackingCode;
            DeliveryFee = deliveryFee;
            this.Destination = destination.GetFullAddress();
        }

        public Shipment(string trackingCode) : this("Unknown", 1, trackingCode, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public string Tracking_Code
        {
            get => TrackingCode;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    TrackingCode = value;
                }
                else
                {
                    Console.WriteLine("Tracking code cannot be null or empty.");
                }

            }
        }

        public string description
        {
            get => Description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    Description = value;
                }
                else
                {
                    Console.WriteLine("Description cannot be null or empty.");
                }

            }
        }

        public double weight
        {
            get => Weight;
            set
            {
                if (value > 0)
                {
                    Weight = value;
                }
                else
                {
                    Console.WriteLine("Weight must be greater than zero.");
                }
            }
        }

        public decimal deliveryFee
        {
            get => DeliveryFee;
            set
            {
                if (value > 0)
                {
                    DeliveryFee = value;
                }
                else
                {
                    Console.WriteLine("Delivery fee must be greater than zero.");
                }
            }
        }

        public decimal EstimatedCost()
        {
            return DeliveryFee + (decimal)(Weight * 5);
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight} KG \nDelivery Fee: {DeliveryFee} EGP\nDestination: {Destination}\nEstimated Cost: {EstimatedCost()} EGP");
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
            else
            {
                Console.WriteLine("Delivery fee must be greater than zero.");
            }

        }
    }

    public struct DeliveryCenter 
    {
        private Shipment[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }
        
        public Shipment this[int index]
        {
            get
            {
                if(index < shipments.Length && index >= 0)
                {
                    return shipments[index];
                }
                else
                {
                    return default;
                }
            }

            set
            {
                if (index < shipments.Length && index >= 0)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].Tracking_Code == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }

        public int Length { get; internal set; }

        public bool AddShipment(Shipment shipment)
        {
            for(int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].Tracking_Code == null)
                {
                    shipments[i] = shipment;
                    
                    return true;
                }
            }
            return false;
        }


    }
}

