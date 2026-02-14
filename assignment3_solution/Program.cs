using System.Diagnostics;
using System.Linq.Expressions;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Timers;
using static System.Collections.Specialized.BitVector32;

namespace assignment3_solution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            var stopwatch1 = Stopwatch.StartNew();
            string productList = "";
            for (int i = 1; i <= 5000; i++)
            {
                productList += "PROD-" + i + ",";
            }
            stopwatch1.Stop();


            ////(a)Explain why this code is inefficient.Reference what happens in memory.
            ////--> This code is inefficient because strings in C# are immutable, meaning that every time you concatenate a new string to `productList`,
            ////a new string object is created in memory,which can lead to increased memory usage 


            ////(b)Rewrite this code using StringBuilder to be more efficient
            var stopwatch2 = Stopwatch.StartNew();
            var stringBuilder = new StringBuilder();

            for (int i = 1; i <= 5000; i++)
            {
                stringBuilder.Append("PROD-" + i + ",");
            }
            string productList2 = stringBuilder.ToString();
            stopwatch2.Stop();
            ////(c)Add timing code(using Stopwatch) to both versions and report the time difference.
            Console.WriteLine($"  String (+)      : {stopwatch1.ElapsedMilliseconds}ms");
            Console.WriteLine($"  StringBuilder   : {stopwatch2.ElapsedMilliseconds}ms");

            #endregion


            #region Q2
            Console.WriteLine("Cinema Ticket Pricing System");

            // Read and validate age
            int age;
            while (true)
            {
                Console.Write("Enter age: ");
                var ageInput = Console.ReadLine();
                if (int.TryParse(ageInput, out age) && age >= 0)
                    break;
                Console.WriteLine("Invalid age. Please enter a non-negative integer.");
            }

            // Read and validate day of week (1-7, 6=Fri, 7=Sat)
            int dayOfWeek;
            while (true)
            {
                Console.Write("Enter day of week (1-7, where 6=Fri and 7=Sat): ");
                var dayInput = Console.ReadLine();
                if (int.TryParse(dayInput, out dayOfWeek) && dayOfWeek >= 1 && dayOfWeek <= 7)
                    break;
                Console.WriteLine("Invalid day. Please enter a number between 1 and 7.");
            }

            // Read and validate student ID (yes/no)
            bool isStudent = false;
            while (true)
            {
                Console.Write("Do you have a student ID? (yes/no): ");
                var studentInput = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
                if (studentInput == "yes" || studentInput == "y")
                {
                    isStudent = true;
                    break;
                }
                else if (studentInput == "no" || studentInput == "n")
                {
                    isStudent = false;
                    break;
                }
                Console.WriteLine("Please answer 'yes' or 'no'.");
            }

            // Determine base price using if-else-if-else
            decimal basePrice;
            if (age < 5)
            {
                basePrice = 0m;
            }
            else if (age <= 12)
            {
                basePrice = 30m;
            }
            else if (age <= 59)
            {
                basePrice = 50m;
            }
            else
            {
                basePrice = 25m;
            }

            bool isWeekend = (dayOfWeek == 6 || dayOfWeek == 7);

            
            decimal weekendCharge = (basePrice > 0m && isWeekend) ? 10m : 0m;

            decimal priceAfterCharge = basePrice + weekendCharge;

            
            decimal studentDiscount = (basePrice > 0m && isStudent) ? priceAfterCharge * 0.20m : 0m;

            decimal finalPrice = priceAfterCharge - studentDiscount;

            Console.WriteLine();
            Console.WriteLine("Price breakdown:");
            Console.WriteLine($"  Base price          : {basePrice:0.00} LE");
            Console.WriteLine($"  Weekend charge   : {weekendCharge:0.00} LE{(isWeekend ? " (applied)" : "")}");
            Console.WriteLine($"  Price after charge: {priceAfterCharge:0.00} LE");
            Console.WriteLine($"  Student discount    : -{studentDiscount:0.00} LE{(isStudent ? " (20% student)" : "")}");
            Console.WriteLine($"  -------------------------------");
            Console.WriteLine($"  Final price         : {finalPrice:0.00} LE");

            if (basePrice == 0m)
            {
                Console.WriteLine("Note: Ticket is free for children under 5. No surcharges or discounts apply.");
            }

            #endregion


            #region Q3
            string fileExtension = ".pdf";
            string fileType;

            if (fileExtension == ".pdf")
                fileType = "PDF Document";
            else if (fileExtension == ".docx" || fileExtension == ".doc")
                fileType = "Word Document";
            else if (fileExtension == ".xlsx" || fileExtension == ".xls")
                fileType = "Excel Spreadsheet";
            else if (fileExtension == ".jpg" || fileExtension == ".png" || fileExtension == ".gif")
                fileType = "Image File";
            else
                fileType = "Unknown File Type";

            //(a)A traditional switch statement
            switch (fileExtension)
            {
                case ".pdf":
                    fileType = "PDF Document";
                    break;
                case ".docx":
                case ".doc":
                    fileType = "Word Document";
                    break;
                case ".xlsx":
                case ".xls":
                    fileType = "Excel Spreadsheet";
                    break;
                case ".jpg":
                case ".png":
                case ".gif":
                    fileType = "Image File";
                    break;
                default:
                    fileType = "Unknown File Type";
                    break;
            }
            //(b)A switch expression
            fileType = fileExtension switch
            {
                ".pdf" => "PDF Document",
                ".docx" or ".doc" => "Word Document",
                ".xlsx" or ".xls" => "Excel Spreadsheet",
                ".jpg" or ".png" or ".gif" => "Image File",
                _ => "Unknown File Type"
            };



            #endregion

            #region Q4
            int temperature = 35;

            
            string weatherAdvice = temperature < 0 ? "Freezing! Stay indoors."
                : temperature < 15 ? "Cold. Wear a jacket."
                : temperature < 25 ? "Pleasant weather."
                : temperature < 35 ? "Warm. Stay hydrated."
                : "Hot! Avoid sun exposure.";

            // Answer: Is the ternary version more readable? When to choose which?
            //The ternary operator OK for short, simple conditional assignments
            //However, for complex logic or when you need multiple statements per branch,
            //if-else is more readable and maintainable.
            //Choose ternary for simple value selection; choose if-else for clarity, debugging, or complex branches.


            #endregion
        }
    }
}
