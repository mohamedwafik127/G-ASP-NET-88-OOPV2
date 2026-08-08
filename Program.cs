using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace ConsoleApp2;

public class Program
{
    public static void Main()
    {
        #region Question_01

        //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

        //DeliveryAddress DeliveryAddress = new DeliveryAddress()
        //{
        //    City = "Alex",
        //    Street = "AlBetach"
        //};



        //DeliveryAddress newDeliveryAddress = DeliveryAddress;

        //newDeliveryAddress.City = "Cairo";
        //newDeliveryAddress.Street = "Talaat Harb";

        //Console.WriteLine(DeliveryAddress);
        //Console.WriteLine(newDeliveryAddress);

        //Since DeliveryAddress is a struct (value type) copying it creates a separate copy Any modifications made to the copied variable affect only the copy and do not change the original variable.

        //Customer customer = new Customer()
        //{
        //    Name = "Medo"
        //};

        //Customer customer1 = customer;
        //customer1.Name = "Wafik";

        //Console.WriteLine(customer);
        //Console.WriteLine(customer1);

        //Since Customer is a class (reference type) copying it into another variable copies only the reference to the object so they will be the same in the end
        #endregion

        #region Question_02
        //A)
        //1.All fields are public.
        //-Any code can access and modify the fields directly.
        //-The struct does not protect its internal data.
        //2.No validation of data.
        //-Invalid values can be assigned, such as a negative Weight or DeliveryFee, or an empty Description.
        //-There is no way to ensure the object remains in a valid state.
        //3.No controlled access through properties or methods.
        //-Since fields are modified directly, the struct cannot enforce business rules or perform actions when values change (such as validating input or calculating the delivery fee).

        //B)
        //Private fields hide the internal data,
        //while public properties provide controlled access to it.
        //Properties can validate input,
        //prevent invalid values, and enforce business rules, improving data security and maintaining the object's integrity.

        #endregion

        #region Question_03

        //Smart Delivery Management System

        //DeliveryAddress deliveryAddress1 = new DeliveryAddress("Alex", "AlBetach", 10);
        //DeliveryAddress deliveryAddress2 = deliveryAddress1;

        //deliveryAddress2.City = "Cairo";
        //deliveryAddress2.Street = "Talaat Harb";
        //deliveryAddress2.BuildingNumber = 15;

        //Console.WriteLine(deliveryAddress1.GetFullAddress());
        //Console.WriteLine(deliveryAddress2.GetFullAddress());

        #endregion

        #region Question_04

        //6. In Main, build a Console Application that does the following:
        //        a)	a.Create a DeliveryCenter.
        //        b)	b.Read data for three shipments from the user.
        //        c) c.Create each Shipment and add it to the DeliveryCenter.
        //        d)	d.Print the three shipments using the integer indexer.
        //        e)	e.Ask the user to enter a tracking code.
        //f)	f.Search for the shipment using the string indexer.
        //g)	g.Print the shipment if found; otherwise print:Shipment not found.
        //h)	Demonstrate the DeliveryAddress struct copy behavior.

        //DeliveryCenter deliveryCenter = new DeliveryCenter();
        //Shipment shipment = new Shipment();
        //DeliveryAddress deliveryAddress = new DeliveryAddress();

        //for (int i = 1; i <= 3; i++)
        //{
        //    Console.WriteLine($"Enter Shipment {i} Data");
        //    do
        //    {
        //        Console.Write("Tracking Code: ");
        //        shipment.Tracking_Code = Console.ReadLine();
        //    }
        //    while (string.IsNullOrWhiteSpace(shipment.Tracking_Code));

        //    do
        //    {
        //        Console.Write("Description: ");
        //        shipment.description = Console.ReadLine();
        //    }
        //    while (shipment.description == "Unknown" || string.IsNullOrWhiteSpace(shipment.description));

        //    double WeightInput;
        //    Console.Write("Weight: ");
        //    while (!double.TryParse(Console.ReadLine(), out WeightInput) || WeightInput <= 0)
        //    {
        //        shipment.weight = WeightInput;
        //        Console.Write("Weight: ");
        //    }
        //    shipment.weight = WeightInput;

        //    Console.Write("Delivery Fee: ");

        //    decimal DeliveryInput;
        //    while (!decimal.TryParse(Console.ReadLine(), out DeliveryInput) || DeliveryInput <= 0)
        //    {
        //        shipment.deliveryFee = DeliveryInput;
        //        Console.Write("Delivery Fee: ");
        //    }
        //    shipment.deliveryFee = DeliveryInput;

        //    do
        //    {
        //        Console.Write("City: ");
        //        deliveryAddress.City_ = Console.ReadLine();
        //    }
        //    while (string.IsNullOrWhiteSpace(deliveryAddress.City_));

        //    do
        //    {
        //        Console.Write("Street: ");
        //        deliveryAddress.Street_ = Console.ReadLine();
        //    }
        //    while (string.IsNullOrWhiteSpace(deliveryAddress.Street_));

        //    Console.Write("Building Number: ");
        //    int BuildingNumberInput;
        //    while (!int.TryParse(Console.ReadLine(), out BuildingNumberInput) || BuildingNumberInput <= 0)
        //    {
        //        deliveryAddress.BuildingNumber_ = BuildingNumberInput;
        //        Console.Write("Building Number: ");
        //    }
        //    deliveryAddress.BuildingNumber_ = BuildingNumberInput;

        //    shipment.Destination = deliveryAddress.GetFullAddress();

        //    if (deliveryCenter.AddShipment(shipment))
        //    {
        //        Console.WriteLine("Shipment added successfully!");
        //        Console.WriteLine();
        //    }
        //    else
        //    {
        //        Console.WriteLine("Shipment is not added!");
        //    }

        //    deliveryCenter.Length = i;
        //}

        //Console.WriteLine("--- All Shipments ---");
        //Console.WriteLine();

        //for (int i = 0; i < deliveryCenter.Length; i++)
        //{
        //    Shipment AllShipments = deliveryCenter[i];
        //    AllShipments.PrintShipment();
        //    Console.WriteLine();
        //}
        //Console.WriteLine();

        //Console.WriteLine("Do You want To Search An Item\nYes\nNo");
        //switch (Console.ReadLine())
        //{
        //    case "Yes":
        //        Console.Write("Enter a tracking code to search: ");
        //        Shipment found = deliveryCenter[Console.ReadLine()];
        //        if (found.Tracking_Code != null)
        //        {
        //            Console.WriteLine();
        //            Console.WriteLine($"Shipment found: {found.Tracking_Code} - {found.description}");
        //        }
        //        else
        //        {
        //            Console.WriteLine("No shipment found with that tracking code.");
        //        }
        //        Console.WriteLine();
        //        break;

        //    case "No":
        //        break;

        //    default:
        //        Console.WriteLine("Invalid input.");
        //        break;
        //}

        

        //Console.WriteLine("--- Struct Copy Test ---");

        //DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        //DeliveryAddress copied = original;

        //copied.Street_ = "Makram Ebeid Street";
        //copied.BuildingNumber_ = 20;

        //Console.WriteLine($"Original Address: {original.BuildingNumber_} {original.Street_}, {original.City_}");
        //Console.WriteLine($"Copied Address: {copied.BuildingNumber_} {copied.Street_}, {copied.City_}");

        #endregion

    }
    }


    //public class Customer
    //{
    //    public string Name;

    //    public override string ToString()
    //    {
    //        return Name;
    //    }
    //}
