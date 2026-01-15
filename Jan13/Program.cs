// // // // // using System;
// // // // // using System.Collections.Generic;

// // // // // public class Program
// // // // // {
// // // // //     public static void Main(string[] args)
// // // // //     {
// // // // //         string input = Console.ReadLine();

// // // // //         if (string.IsNullOrWhiteSpace(input))
// // // // //         {
// // // // //             Console.WriteLine("Invalid input");
// // // // //             return;
// // // // //         }

// // // // //         string[] tokens = input.Split(' ');
// // // // //         List<int> numbers = new List<int>();

// // // // //         // Validate and parse
// // // // //         foreach (string token in tokens)
// // // // //         {
// // // // //             int value;
// // // // //             if (!int.TryParse(token, out value))
// // // // //             {
// // // // //                 Console.WriteLine("Invalid input");
// // // // //                 return;
// // // // //             }
// // // // //             numbers.Add(value);
// // // // //         }

// // // // //         // Square each number
// // // // //         List<int> squared = new List<int>();
// // // // //         foreach (int num in numbers)
// // // // //         {
// // // // //             squared.Add(num * num);
// // // // //         }

// // // // //         // Sort in ascending order
// // // // //         squared.Sort();

// // // // //         // Output result
// // // // //         Console.WriteLine(string.Join(" ", squared));
// // // // //     }
// // // // // }






// // // // using System;

// // // // namespace GymStream
// // // // {
// // // //     public class InvalidTierException : Exception
// // // //     {
// // // //         public InvalidTierException(string message) : base(message) { }
// // // //     }

// // // //     public class Membership
// // // //     {
// // // //         public string Tier { get; set; }
// // // //         public int DurationInMonths { get; set; }
// // // //         public double BasePricePerMonth { get; set; }

// // // //         public bool ValidateEnrollment()
// // // //         {
// // // //             if (Tier != "Basic" && Tier != "Premium" && Tier != "Elite")
// // // //             {
// // // //                 throw new InvalidTierException(
// // // //                     "Tier not recognized. Please choose an available membership plan."
// // // //                 );
// // // //             }

// // // //             if (DurationInMonths <= 0)
// // // //             {
// // // //                 throw new Exception("Duration must be at least one month.");
// // // //             }

// // // //             return true;
// // // //         }

// // // //         public double CalculateTotalBill()
// // // //         {
// // // //             double total = DurationInMonths * BasePricePerMonth;
// // // //             double discountRate = 0;

// // // //             switch (Tier)
// // // //             {
// // // //                 case "Basic":
// // // //                     discountRate = 0.02;
// // // //                     break;
// // // //                 case "Premium":
// // // //                     discountRate = 0.07;
// // // //                     break;
// // // //                 case "Elite":
// // // //                     discountRate = 0.12;
// // // //                     break;
// // // //             }

// // // //             return total - (total * discountRate);
// // // //         }
// // // //     }

// // // //     public class Program
// // // //     {
// // // //         static void Main(string[] args)
// // // //         {
// // // //             Membership member = new Membership();

// // // //             try
// // // //             {
// // // //                 Console.WriteLine("--- GymStream Enrollment Portal ---");

// // // //                 Console.Write("Enter membership tier (Basic/Premium/Elite): ");
// // // //                 member.Tier = Console.ReadLine();

// // // //                 Console.Write("Enter duration in months: ");
// // // //                 member.DurationInMonths = Convert.ToInt32(Console.ReadLine());

// // // //                 Console.Write("Enter base price per month: ");
// // // //                 member.BasePricePerMonth = Convert.ToDouble(Console.ReadLine());

// // // //                 if (member.ValidateEnrollment())
// // // //                 {
// // // //                     Console.WriteLine("\nEnrollment Successful.");
// // // //                     double finalBill = member.CalculateTotalBill();
// // // //                     Console.WriteLine($"Total amount after discount: {finalBill:F2}");
// // // //                 }
// // // //             }
// // // //             catch (InvalidTierException ex)
// // // //             {
// // // //                 Console.WriteLine($"\nError: {ex.Message}");
// // // //             }
// // // //             catch (Exception ex)
// // // //             {
// // // //                 Console.WriteLine($"\nError: {ex.Message}");
// // // //             }

// // // //             Console.ReadKey();
// // // //         }
// // // //     }
// // // // }





// // // using System;

// // // namespace HealthSyncApp
// // // {
// // //     public abstract class Consultant
// // //     {
// // //         public string Id { get; set; }
// // //         public string Name { get; set; }
// // //         public double PayoutAmount { get; set; }

// // //         public bool ValidateConsultantId()
// // //         {
// // //             if (string.IsNullOrEmpty(Id) || Id.Length != 6)
// // //                 return false;

// // //             return Id.StartsWith("DR") && int.TryParse(Id.Substring(2), out _);
// // //         }

// // //         public abstract void CalculateGrossPayout();

// // //         public virtual double GetTaxRate()
// // //         {
// // //             return PayoutAmount > 5000 ? 0.15 : 0.05;
// // //         }

// // //         public void ApplyTax()
// // //         {
// // //             double tax = PayoutAmount * GetTaxRate();
// // //             PayoutAmount -= tax;
// // //         }
// // //     }

// // //     public class InHouse : Consultant
// // //     {
// // //         public double MonthlyStipend { get; set; }

// // //         public override void CalculateGrossPayout()
// // //         {
// // //             double allowance = MonthlyStipend * 0.20;
// // //             double bonus = MonthlyStipend * 0.10;
// // //             PayoutAmount = MonthlyStipend + allowance + bonus;
// // //         }
// // //     }

// // //     public class Visiting : Consultant
// // //     {
// // //         public int ConsultationsCount { get; set; }
// // //         public int RatePerVisit { get; set; }

// // //         public override void CalculateGrossPayout()
// // //         {
// // //             PayoutAmount = ConsultationsCount * RatePerVisit;
// // //         }

// // //         public override double GetTaxRate()
// // //         {
// // //             return 0.10;
// // //         }
// // //     }

// // //     class Program
// // //     {
// // //         static void Main(string[] args)
// // //         {
// // //             try
// // //             {
// // //                 Console.WriteLine("1. In-House");
// // //                 Console.WriteLine("2. Visiting");
// // //                 int choice = int.Parse(Console.ReadLine());

// // //                 Consultant consultant = choice == 1 ? new InHouse() : new Visiting();

// // //                 Console.WriteLine("Enter Consultant ID:");
// // //                 consultant.Id = Console.ReadLine();

// // //                 if (!consultant.ValidateConsultantId())
// // //                 {
// // //                     Console.WriteLine("Invalid doctor id");
// // //                     return;
// // //                 }

// // //                 Console.WriteLine("Enter Name:");
// // //                 consultant.Name = Console.ReadLine();

// // //                 if (consultant is InHouse ih)
// // //                 {
// // //                     Console.WriteLine("Enter Monthly Stipend:");
// // //                     ih.MonthlyStipend = double.Parse(Console.ReadLine());
// // //                 }
// // //                 else if (consultant is Visiting v)
// // //                 {
// // //                     Console.WriteLine("Enter Consultations Count:");
// // //                     v.ConsultationsCount = int.Parse(Console.ReadLine());
// // //                     Console.WriteLine("Enter Rate Per Visit:");
// // //                     v.RatePerVisit = int.Parse(Console.ReadLine());
// // //                 }

// // //                 consultant.CalculateGrossPayout();
// // //                 double gross = consultant.PayoutAmount;
// // //                 consultant.ApplyTax();

// // //                 Console.WriteLine($"Gross Payout: {gross:F2}");
// // //                 Console.WriteLine($"Net Payout: {consultant.PayoutAmount:F2}");
// // //             }
// // //             catch
// // //             {
// // //                 Console.WriteLine("Invalid input");
// // //             }
// // //         }
// // //     }
// // // }






// // using System;

// // namespace LogisticsApp
// // {
// //     // --- DATA MODEL LAYER ---
// //     public class Shipment
// //     {
// //         public string ShipmentCode { get; set; }
// //         public string TransportMode { get; set; }
// //         public double Weight { get; set; }
// //         public int StorageDays { get; set; }
// //     }

// //     // --- BUSINESS LOGIC LAYER ---
// //     public class ShipmentDetails : Shipment
// //     {
// //         /// <summary>
// //         /// Validates if the ShipmentCode follows the "GC#NNNN" format.
// //         /// </summary>
// //         public bool ValidateShipmentCode()
// //         {
// //             // Rule 1: Length must be exactly 7
// //             if (string.IsNullOrEmpty(ShipmentCode) || ShipmentCode.Length != 7)
// //                 return false;

// //             // Rule 2: Must start with "GC#"
// //             if (!ShipmentCode.StartsWith("GC#"))
// //                 return false;

// //             // Rule 3: Remaining characters must be digits
// //             return int.TryParse(ShipmentCode.Substring(3), out _);
// //         }

// //         /// <summary>
// //         /// Calculates the total cost based on TransportMode, Weight, and StorageDays.
// //         /// </summary>
// //         public double CalculateTotalCost()
// //         {
// //             double ratePerKg;

// //             // Case-sensitive transport mode pricing
// //             switch (TransportMode)
// //             {
// //                 case "Sea":
// //                     ratePerKg = 15.00;
// //                     break;
// //                 case "Air":
// //                     ratePerKg = 50.00;
// //                     break;
// //                 case "Land":
// //                     ratePerKg = 25.00;
// //                     break;
// //                 default:
// //                     return 0.00;
// //             }

// //             double totalCost = (Weight * ratePerKg) + Math.Sqrt(StorageDays);
// //             return Math.Round(totalCost, 2);
// //         }
// //     }

// //     // --- PRESENTATION LAYER ---
// //     class Program
// //     {
// //         static void Main(string[] args)
// //         {
// //             try
// //             {
// //                 ShipmentDetails shipment = new ShipmentDetails();

// //                 // 1. Input Shipment Code
// //                 Console.WriteLine("Enter the shipment code:");
// //                 shipment.ShipmentCode = Console.ReadLine();

// //                 // 2. Validation Phase
// //                 if (!shipment.ValidateShipmentCode())
// //                 {
// //                     Console.WriteLine("Invalid shipment code");
// //                     return;
// //                 }

// //                 // 3. Input Remaining Details
// //                 Console.WriteLine("Enter transport mode (Sea/Air/Land):");
// //                 shipment.TransportMode = Console.ReadLine();

// //                 Console.WriteLine("Enter weight (kg):");
// //                 shipment.Weight = double.Parse(Console.ReadLine());

// //                 Console.WriteLine("Enter storage days:");
// //                 shipment.StorageDays = int.Parse(Console.ReadLine());

// //                 // 4. Calculation & Output
// //                 double cost = shipment.CalculateTotalCost();
// //                 Console.WriteLine($"The total shipping cost is {cost:F2}");
// //             }
// //             catch
// //             {
// //                 Console.WriteLine("Invalid input");
// //             }
// //         }
// //     }
// // }








// using System;

// namespace SugarBlissBakery
// {
//     // Chocolate class
//     public class Chocolate
//     {
//         public string Flavour { get; set; }
//         public int Quantity { get; set; }
//         public int PricePerUnit { get; set; }
//         public double TotalPrice { get; set; }
//         public double DiscountedPrice { get; set; }

//         // Validates chocolate flavour (case-sensitive)
//         public bool ValidateChocolateFlavour()
//         {
//             return Flavour == "Dark" || Flavour == "Milk" || Flavour == "White";
//         }
//     }

//     class Program
//     {
//         // Calculates total and discounted price
//         public static Chocolate CalculateDiscountedPrice(Chocolate chocolate)
//         {
//             chocolate.TotalPrice = chocolate.Quantity * chocolate.PricePerUnit;

//             double discountPercentage = 0;

//             if (chocolate.Flavour == "Dark")
//                 discountPercentage = 18;
//             else if (chocolate.Flavour == "Milk")
//                 discountPercentage = 12;
//             else if (chocolate.Flavour == "White")
//                 discountPercentage = 6;

//             chocolate.DiscountedPrice =
//                 chocolate.TotalPrice - (chocolate.TotalPrice * discountPercentage / 100);

//             return chocolate;
//         }

//         static void Main(string[] args)
//         {
//             Chocolate chocolate = new Chocolate();

//             Console.WriteLine("Enter the flavour");
//             chocolate.Flavour = Console.ReadLine();

//             Console.WriteLine("Enter the quantity");
//             chocolate.Quantity = int.Parse(Console.ReadLine());

//             Console.WriteLine("Enter the price per unit");
//             chocolate.PricePerUnit = int.Parse(Console.ReadLine());

//             if (!chocolate.ValidateChocolateFlavour())
//             {
//                 Console.WriteLine("Invalid flavour");
//             }
//             else
//             {
//                 chocolate = CalculateDiscountedPrice(chocolate);

//                 Console.WriteLine($"Flavour : {chocolate.Flavour}");
//                 Console.WriteLine($"Quantity : {chocolate.Quantity}");
//                 Console.WriteLine($"Price Per Unit : {chocolate.PricePerUnit}");
//                 Console.WriteLine($"Total Price : {chocolate.TotalPrice}");
//                 Console.WriteLine($"Discounted Price : {chocolate.DiscountedPrice}");
//             }
//         }
//     }
// }








