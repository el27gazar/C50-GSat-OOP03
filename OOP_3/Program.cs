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

//☐ a.Create a Driver.
Console.Write("Enter Driver Id: ");
int driverId = int.TryParse(Console.ReadLine(), out int id) ? id : 1;
Console.Write("Enter Driver Name: ");
string driverName = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Driver Phone Number: ");
string driverPhone = Console.ReadLine() ?? "000-000-0000";
Driver driver = new Driver(driverId, driverName, driverPhone);

//☐ b. Create a DeliveryCenter.
DeliveryCenter deliveryCenter = new DeliveryCenter();
Console.Write("Enter Center Name: ");
deliveryCenter.CenterName = Console.ReadLine() ?? "Default Center";

//☐ c. Assign the Driver to the DeliveryCenter.
deliveryCenter.driver = driver;

//☐ d. Create one StandardShipment.
Console.WriteLine("\n--- Standard Shipment ---");
Console.Write("Enter Tracking Code (e.g. SH001): ");
string standardCode = Console.ReadLine() ?? "SH001";
Console.Write("Enter Description: ");
string standardDescription = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Weight (kg): ");
double standardWeight = double.TryParse(Console.ReadLine(), out double wt1) ? wt1 : 1.0;
Console.Write("Enter Delivery Fee (EGP): ");
decimal standardFee = decimal.TryParse(Console.ReadLine(), out decimal fee1) ? fee1 : 50m;
Console.Write("Enter City: ");
string city1 = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Street: ");
string street1 = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Building Number: ");
int building1 = int.TryParse(Console.ReadLine(), out int b1) ? b1 : 1;
DeliveryAddress address1 = new DeliveryAddress(city1, street1, building1);
StandardShipment standardShipment = new StandardShipment(standardCode, standardDescription, standardWeight, standardFee, address1);

//☐ e. Create one ExpressShipment.
Console.WriteLine("\n--- Express Shipment ---");
Console.Write("Enter Tracking Code (e.g. SH002): ");
string expressCode = Console.ReadLine() ?? "SH002";
Console.Write("Enter Description: ");
string expressDescription = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Weight (kg): ");
double expressWeight = double.TryParse(Console.ReadLine(), out double wt2) ? wt2 : 1.0;
Console.Write("Enter Delivery Fee (EGP): ");
decimal expressFee = decimal.TryParse(Console.ReadLine(), out decimal fee2) ? fee2 : 50m;
Console.Write("Enter City: ");
string city2 = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Street: ");
string street2 = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Building Number: ");
int building2 = int.TryParse(Console.ReadLine(), out int b2) ? b2 : 1;
DeliveryAddress address2 = new DeliveryAddress(city2, street2, building2);
Console.Write("Enter Extra Fee (EGP): ");
decimal extraFee = decimal.TryParse(Console.ReadLine(), out decimal extra) ? extra : 1m;
ExpressShipment expressShipment = new ExpressShipment(expressCode, expressDescription, expressWeight, expressFee, address2, extraFee);

//☐ f. Create one InternationalShipment.
Console.WriteLine("\n--- International Shipment ---");
Console.Write("Enter Tracking Code (e.g. SH003): ");
string internationalCode = Console.ReadLine() ?? "SH003";
Console.Write("Enter Description: ");
string internationalDescription = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Weight (kg): ");
double internationalWeight = double.TryParse(Console.ReadLine(), out double wt3) ? wt3 : 1.0;
Console.Write("Enter Delivery Fee (EGP): ");
decimal internationalFee = decimal.TryParse(Console.ReadLine(), out decimal fee3) ? fee3 : 50m;
Console.Write("Enter City: ");
string city3 = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Street: ");
string street3 = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Building Number: ");
int building3 = int.TryParse(Console.ReadLine(), out int b3) ? b3 : 1;
DeliveryAddress address3 = new DeliveryAddress(city3, street3, building3);
Console.Write("Enter Destination Country: ");
string destinationCountry = Console.ReadLine() ?? "Unknown";
Console.Write("Enter Customs Fee (EGP): ");
decimal customsFee = decimal.TryParse(Console.ReadLine(), out decimal custFee) ? custFee : 1m;
InternationalShipment internationalShipment = new InternationalShipment(internationalCode, internationalDescription, internationalWeight, internationalFee, address3, destinationCountry, customsFee);

//☐ g. Add all shipments to the DeliveryCenter.
deliveryCenter.AddShipment(standardShipment);
deliveryCenter.AddShipment(expressShipment);
deliveryCenter.AddShipment(internationalShipment);

//☐ h. Print all shipments using PrintAllShipments().
Console.WriteLine("\n==========================================");
Console.WriteLine(deliveryCenter.CenterName);
Console.WriteLine("==========================================\n");
Console.WriteLine($"Driver : {deliveryCenter.driver.PhoneNumber}");
Console.WriteLine("\n------------------------------------------\n");
deliveryCenter.PrintAllShipments();

//☐ i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
Console.WriteLine("==========================================");
Console.WriteLine("Printing Using DeliveryHelper...\n");
DeliveryHelper.PrintShipmentDetails(standardShipment);
Console.WriteLine("Standard Shipment Printed Successfully.\n");
DeliveryHelper.PrintShipmentDetails(expressShipment);
Console.WriteLine("Express Shipment Printed Successfully.\n");
DeliveryHelper.PrintShipmentDetails(internationalShipment);
Console.WriteLine("International Shipment Printed Successfully.");
//☐ j.Demonstrate both versions of UpdateWeight().
Console.Write("Enter new weight for Express Shipment: ");
double newWeight = double.TryParse(Console.ReadLine(), out double newWt) ? newWt : 0.0;
expressShipment.WeightUpdate(newWeight);
//-----------------------------
Console.Write("Enter new weight for International Shipment to add : ");
double newWeight2 = double.TryParse(Console.ReadLine(), out double newWt2) ? newWt2 : 0.0;
internationalShipment.WeightUpdate(newWeight2, out string updateMessage2);
Console.WriteLine(updateMessage2);

//☐ k.Build a Shipment[] holding mixed types and print all of them in a loop.
Shipment[] shipments = new Shipment[] { standardShipment, expressShipment, internationalShipment };
foreach (Shipment shipment in shipments)
{
    DeliveryHelper.PrintShipmentDetails(shipment);
}

//☐ l. Demonstrate the sealed class and sealed method (comments + code)
//Console.WriteLine("\n==========================================");
//Console.WriteLine("Sealed Method Demo...\n");
//PriorityInternationalShipment priority = new PriorityInternationalShipment(
//    "PRI001", "Documents", 1.5, 100m, new DeliveryAddress("Cairo", "Tahrir", 5), "USA", 30m);
//priority.GenerateCustomsReport();

// Sealed class: CompletedShipment is a sealed class, so no class can inherit from it.
// public sealed class CompletedShipment : Shipment { ... }
//
// public class ArchivedShipment : CompletedShipment { }
// Compile Error: 'ArchivedShipment' cannot derive from sealed type 'CompletedShipment'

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