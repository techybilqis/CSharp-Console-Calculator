
using System;

namespace Project2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to my Calculator!");

            Console.WriteLine("What arithmetic operation would you like to do?");
            Console.WriteLine("Press 1 for Addition");
            Console.WriteLine("Press 2 for Subtraction");
            Console.WriteLine("Press 3 for Multiplication");
            Console.WriteLine("Press 4 for Division");


            int ops = 0;
            while(true)

            {
                Console.Write("Select an operation: ");
                string input = Console.ReadLine();

                if(!(int.TryParse(input, out ops) && ops >= 1 && ops <= 4)) {
                    Console.WriteLine("Invalid entry, try again");

                }
                else {
                    Console.Write("Please enter the first number: ");
                    decimal num1 = Convert.ToDecimal(Console.ReadLine());

                    Console.Write("Please enter the second number: ");
                    decimal num2 = Convert.ToDecimal(Console.ReadLine());

                    MathsOperation(ops, num1, num2);
                    break;
                }
                
            }
            
         
        }

        static decimal Subtract(decimal x, decimal y) => x - y;
       

        static decimal Addition(decimal x, decimal y) => x + y;
       

        static decimal Multiplication(decimal x, decimal y) => x * y;
       

        static decimal Division(decimal x, decimal y) => x / y;
     

        static void MathsOperation(int ops, decimal num1, decimal num2)
        {
            switch (ops)
            {
                case 1:
                    Console.WriteLine("Result: " + Addition(num1, num2));
                    break;

                case 2:
                    Console.WriteLine("Result: " + Subtract(num1, num2));
                    break;

                case 3:
                    Console.WriteLine("Result: " + Multiplication(num1, num2));
                    break;

                case 4:
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: Cannot divide by zero.");
                    }
                    else
                    {
                        Console.WriteLine("Result: " + Division(num1, num2));
                    }
                    break;

                default:
                    Console.WriteLine("Invalid operation selected.");
                    break;
            }
        }
    }
}
