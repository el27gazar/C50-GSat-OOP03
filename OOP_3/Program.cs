using System.Drawing;
using System.Xml.Linq;
using OOP_3;

Console.WriteLine("El GazaR...");

#region Theoretical Questions
//Q1 Overloading, Overriding, and Binding
//a) What is the difference between Method Overloading and Method Overriding?
// Overloading: same method name in the same class but with different parameters (number or type) defferent signatures. Resolved at compile time.
// Overriding: a child class redefines a virtual/abstract method from its parent with the same signature. Resolved at run time.

//b) What is the difference between Static Binding and Dynamic Binding?
// Static Binding (Early): the compiler decides which method to call at compile time, based on the variable's type. Examples: overloading 
// Dynamic Binding (Late): the method to call is decided at run time, based on the actual object's type. Example: virtual/override.


//Q2 Sealed Classes and Methods
//a) What is the purpose of the sealed keyword when applied to a class?
// It prevents any other class from inheriting from it

//b) What is the difference between a sealed class and a sealed method?
// Sealed class: no class can inherit from it at all.
// Sealed method: only that method can't be overridden again, but the class itself can still be inherited.

//c) Can a sealed method be overridden? Why?
// No, because sealed exists to stop further overriding. It can only be used together with override, so it ends the override chain at that level.

#endregion


#region Practical Questions

//☐ a. Create a Driver.
Console.Write("Enter Driver id : ");
int driverId = int.TryParse(Console.ReadLine(), out int id) ? id : 1;
Console.Write("Enter Dreiver Name : ");
string driverName = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Phone number : ");
string driverPhone = Console.ReadLine() ?? "000-000-0000";
Driver driver = new Driver(driverId, driverName, driverPhone);
//☐ b. Create a DeliveryCenter.

DeliveryCenter deliveryCenter = new DeliveryCenter();
Console.Write("Enter Center Name : ");
deliveryCenter.CenterName= Console.ReadLine() ?? "Default Center";
//☐ c. Assign the Driver to the DeliveryCenter.
deliveryCenter.driver = driver;
//☐ d. Create one StandardShipment.
Console.Write("Enter Standard Id : ");
string standardShipmentId = Console.ReadLine() ?? "STD001";
string descreption = Console.ReadLine() ?? "unknown";
double standardWeight = double.TryParse(Console.ReadLine(), out double wt1) ? wt1 : 0.0;
decimal standdelivryFee = decimal.TryParse(Console.ReadLine(), out decimal fee1) ? fee1 : 0.0m;
DeliveryAddress deliveryAddress = new DeliveryAddress("Minya", "Taha Hussien", 13);

StandardShipment standardShipment = new StandardShipment(standardShipmentId,descreption,standardWeight,standdelivryFee,deliveryAddress);
//☐ e. Create one ExpressShipment.
string expressShipmentId = Console.ReadLine() ?? "EXP001";
string expressShipmentType = Console.ReadLine() ?? "Overnight";
double weight = double.TryParse(Console.ReadLine(), out double wt) ? wt : 0.0;
decimal delivryFee = decimal.TryParse(Console.ReadLine(), out decimal fee) ? fee : 0.0m;
decimal ExtraFee = decimal.TryParse(Console.ReadLine(), out decimal extra) ? extra : 0.0m;
ExpressShipment expressShipment = new ExpressShipment(expressShipmentId, expressShipmentType, weight, delivryFee, deliveryAddress, ExtraFee);
//☐ f. Create one InternationalShipment.
string internationalShipmentId = Console.ReadLine() ?? "INT001";
string description = Console.ReadLine() ?? "Default Description";
double weightInt = double.TryParse(Console.ReadLine(), out double wtInt) ? wtInt : 0.0;
decimal internationalFee = decimal.TryParse(Console.ReadLine(), out decimal intFee) ? intFee : 0.0m;
string destinationCountry = Console.ReadLine() ?? "Default Country";
decimal customsFee = decimal.TryParse(Console.ReadLine(), out decimal custFee) ? custFee : 0.0m;
InternationalShipment internationalShipment = new InternationalShipment(internationalShipmentId, description, weightInt, internationalFee, deliveryAddress,destinationCountry, customsFee);
//☐ g. Add all shipments to the DeliveryCenter.
deliveryCenter.AddShipment(standardShipment);
deliveryCenter.AddShipment(expressShipment);
deliveryCenter.AddShipment(internationalShipment);
//☐ h. Print all shipments using PrintAllShipments().
deliveryCenter.PrintAllShipments();
//☐ i.Call DeliveryHelper.PrintShipmentDetails() for each shipment.
DeliveryHelper.PrintShipmentDetails(expressShipment);
DeliveryHelper.PrintShipmentDetails(internationalShipment);
DeliveryHelper.PrintShipmentDetails(standardShipment);
//☐ j.Demonstrate both versions of UpdateWeight().
Console.Write("Enter new weight for Express Shipment: ");
double newWeight = double.TryParse(Console.ReadLine(), out double newWt) ? newWt : 0.0;
expressShipment.WeightUpdate(newWeight, out string updateMessage);
Console.WriteLine(updateMessage);
//------------
Console.Write("Enter new weight for International Shipment: ");
double newWeight2 = double.TryParse(Console.ReadLine(), out double newWt2) ? newWt2 : 0.0;
internationalShipment.WeightUpdate(newWeight2, out string updateMessage2);
 Console.WriteLine(updateMessage2);

//☐ k.Build a Shipment[] holding mixed types and print all of them in a loop.
Shipment[] shipments = new Shipment[] { standardShipment, expressShipment, internationalShipment };
foreach (Shipment shipment in shipments)
{
    DeliveryHelper.PrintShipmentDetails(shipment);
}
//☐ l.Demonstrate the sealed class and sealed method(comments )

// Sealed class: CompletedShipment is a sealed class, so no class can inherit from it.
// public sealed class CompletedShipment : Shipment { ... }
//
// public class ArchivedShipment : CompletedShipment { }
//  Compile Error: 'ArchivedShipment' cannot derive from sealed type 'CompletedShipment'

// Sealed method: PriorityInternationalShipment overrides GenerateCustomsReport() from
// InternationalShipment and marks the override as sealed.
// public sealed override void GenerateCustomsReport() { ... }
//
// public class SuperPriorityShipment : PriorityInternationalShipment
// {
//     public override void GenerateCustomsReport() { }
// }
// Compile Error: cannot override inherited member 'PriorityInternationalShipment.GenerateCustomsReport()' because it is sealed

#endregion