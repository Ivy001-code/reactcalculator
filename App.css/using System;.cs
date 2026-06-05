using System;
using System.Collections.Generic;

namespace CalculatorCLI
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Simple Calculator (C#) ===");
            Console.WriteLine("Supports +, -, *, /");
            
            // History stores last 3 calculations (oldest first)
            Queue<string> history = new Queue<string>();
            
            bool running = true;
            while (running)
            {
                // Display history (bonus)
                if (history.Count > 0)
                {
                    Console.WriteLine("\n--- Last 3 calculations ---");
                    foreach (string entry in history)
                        Console.WriteLine(entry);
                    Console.WriteLine("----------------------------");
                }

                // Get first number
                double num1 = GetNumber("Enter first number: ");
                
                // Get operator
                string op = GetOperator();
                
                // Get second number
                double num2 = GetNumber("Enter second number: ");
                
                // Perform calculation
                double result = 0;
                bool valid = true;
                
                switch (op)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 == 0)
                        {
                            Console.WriteLine("Error: Division by zero!");
                            valid = false;
                        }
                        else
                            result = num1 / num2;
                        break;
                    default:
                        Console.WriteLine("Invalid operator!");
                        valid = false;
                        break;
                }
                
                if (valid)
                {
                    Console.WriteLine($"\nResult: {num1} {op} {num2} = {result}");
                    
                    // Store calculation in history (keep only last 3)
                    string calculation = $"{num1} {op} {num2} = {result}";
                    if (history.Count == 3)
                        history.Dequeue();
                    history.Enqueue(calculation);
                }
                
                // Ask to continue or exit
                Console.Write("\nDo another calculation? (y/n): ");
                string answer = Console.ReadLine()?.Trim().ToLower();
                if (answer != "y")
                    running = false;
            }
            
            Console.WriteLine("Goodbye!");
        }
        
        static double GetNumber(string prompt)
        {
            double number;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out number))
                    return number;
                Console.WriteLine("Invalid number. Please try again.");
            }
        }
        
        static string GetOperator()
        {
            string[] validOps = { "+", "-", "*", "/" };
            while (true)
            {
                Console.Write("Enter operator (+, -, *, /): ");
                string op = Console.ReadLine();
                if (Array.Exists(validOps, o => o == op))
                    return op;
                Console.WriteLine("Invalid operator. Use +, -, * or /.");
            }
        }
    }
}