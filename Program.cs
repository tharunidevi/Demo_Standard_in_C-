using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Standard_in_C_
{
    public static class StringExtensions
    {
        // this is an extension method for the string class
        public static bool IsPalindrome(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return false; // Check for null or empty strings
            var reversed = new string(str.Reverse().ToArray());
            return string.Equals(str, reversed, StringComparison.OrdinalIgnoreCase);
        }
        public static bool Iscapitalize(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return false; // Check for null or empty strings
            return char.IsUpper(str[0]);
        }
        public static int CountVowels(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return 0; // Check for null or empty strings
            return str.Count(c => "aeiouAEIOU".Contains(c)); // Count vowels in the string
        }
        public static (int sum, int Product ) CalculateSumAndProduct(this int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
                return (0, 0); // Check for null or empty arrays
            int sum = numbers.Sum(); // Calculate the sum of the array
            int product = numbers.Aggregate(1, (acc, x) => acc * x); // Calculate the product of the array
            return (sum, product);
        }
    }
    public class PaternMatchingDemo
    {
        void PrintTypes(Object obj)
        {
            if (obj is double d)
            {
                Console.WriteLine($"This is a double: {d}");
            }
            else if (obj is string s)
            {
                Console.WriteLine($"This is a string: {s}");
            }
            else
            {
                Console.WriteLine("Unknown type");
            }
        }
    }
            public class LocalFunction
            {
              void calculateAndDisplay(int a, int b)
              {
                int Add(int x, int y) => x + y; // Local function to add two numbers
                Console.WriteLine($"Addition Result : {Add(a, b)}");
              }
            }
        public class RefandOUT_variables
        {
            public static ref int FindFirstEven(ref int[] numbers)
            {
               for (int i =0; i < numbers.Length; i++)
                {
                    if (numbers[i] % 2 == 0)
                    {
                        return ref numbers[i]; // Return a reference to the first even number
                    }
                    
                }
                throw new Exception(" no even number found");
            }
        }
   public class StudentExperssion_Boided_Member
    {
        private string _name;

        public StudentExperssion_Boided_Member(string name) => _name = name;
        public string Display => $"Student Name : {_name}";
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // This is a simple C# program that demonstrates the use of the Console class
            // to read input from the user and write output to the console.
            //Console.WriteLine("Hello, World!"); // Print a greeting message to the console
            //Console.Write("Please enter your name: "); // Prompt the user for their name
            //string name = Console.ReadLine(); // Read the user's input
            //Console.WriteLine($"Welcome, {name}!"); // Greet the user with their name
            //Console.WriteLine("Press any key to exit..."); // Prompt to exit
            //Console.ReadKey(); // Wait for a key press before closing the console

            //Extension methods in C#
            // Wt is the use of extension methods in C#?
            // Extension methods allow you to add new methods to existing types without modifying their source code.

            var (_, age, role) = GetEmployee();
            DisplayRole(role);
            Console.WriteLine($"Experience: ");
            if(int.TryParse("19", out int empAge) )
            {
                Console.WriteLine($"Age verified : {empAge}");
            }
            Employee emp = new Employee { Name = "Rahul", Role = "manager" };
            Console.WriteLine(emp.Info );
            int[] salaries = { 30000, 40000, 60000 };
            ref int targetSalary = ref Find(ref salaries, 40000);
            targetSalary = 70000;
            Console.WriteLine($"Updated salary: {salaries[1]}");
        } // main ends
        static (string, int, string) GetEmployee() => ("Tharuni", 19, "Developer");
        static void DisplayRole(string Role)
        {
            if (Role is "Manager")
            {
                Console.WriteLine("Welcome Manager..!");
            }
            else if (Role is "Developer")
            {
                Console.WriteLine("Welcome Developer");
            }
            else
            {
                Console.WriteLine("Welcoming staff");
            }
        }
        static int CalculateExperience(int joinYear)
        {
            int Current() => DateTime.Now.Year;
            return Current() - joinYear;
        }
        public static ref int Find(ref int[] arr, int value)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == value)
                {
                    return ref arr[i];
                }
            }
            throw new Exception("valu not found");
        }


        }
    }



