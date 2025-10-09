using System;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            var calculator = new SimpleCalculator();
            bool continueCalculating = true;

            Console.WriteLine("=== Simple Calculator ===");
            Console.WriteLine("Supports: +, -, *, /, sin, cos, tan");
            Console.WriteLine("Type 'quit' or 'exit' to close the application");
            Console.WriteLine();

            while (continueCalculating)
            {
                try
                {
                    // Get first number
                    Console.Write("Enter first number: ");
                    string? input1 = Console.ReadLine();
                    
                    if (ShouldExit(input1))
                        break;

                    if (string.IsNullOrWhiteSpace(input1) || !double.TryParse(input1, out double num1))
                    {
                        Console.WriteLine("Invalid number! Please try again.");
                        continue;
                    }

                    // Get operator
                    Console.Write("Enter operator (+, -, *, /, sin, cos, tan): ");
                    string? operation = Console.ReadLine();
                    
                    if (ShouldExit(operation))
                        break;

                    if (string.IsNullOrWhiteSpace(operation))
                    {
                        Console.WriteLine("Invalid operator! Please try again.");
                        continue;
                    }

                    // Check if it's a trigonometric function (unary operation)
                    bool isTrigFunction = operation.Equals("sin", StringComparison.OrdinalIgnoreCase) ||
                                         operation.Equals("cos", StringComparison.OrdinalIgnoreCase) ||
                                         operation.Equals("tan", StringComparison.OrdinalIgnoreCase);

                    double result;
                    
                    if (isTrigFunction)
                    {
                        // Handle trigonometric functions
                        Console.Write("Use degrees (d) or radians (r)? [default: degrees]: ");
                        string? angleType = Console.ReadLine();
                        
                        if (ShouldExit(angleType))
                            break;

                        bool useDegrees = string.IsNullOrWhiteSpace(angleType) || 
                                         !angleType.Equals("r", StringComparison.OrdinalIgnoreCase);

                        double angleInRadians = useDegrees ? calculator.DegreesToRadians(num1) : num1;

                        result = operation.ToLower() switch
                        {
                            "sin" => calculator.Sin(angleInRadians),
                            "cos" => calculator.Cos(angleInRadians),
                            "tan" => calculator.Tan(angleInRadians),
                            _ => throw new InvalidOperationException("Unknown trigonometric operation")
                        };

                        string angleUnit = useDegrees ? "degrees" : "radians";
                        Console.WriteLine($"Result: {operation}({num1} {angleUnit}) = {result}");
                    }
                    else
                    {
                        // Handle binary operations
                        if (operation != "+" && operation != "-" && operation != "*" && operation != "/")
                        {
                            Console.WriteLine("Invalid operator! Please use +, -, *, /, sin, cos, or tan");
                            continue;
                        }

                        // Get second number
                        Console.Write("Enter second number: ");
                        string? input2 = Console.ReadLine();
                        
                        if (ShouldExit(input2))
                            break;

                        if (string.IsNullOrWhiteSpace(input2) || !double.TryParse(input2, out double num2))
                        {
                            Console.WriteLine("Invalid number! Please try again.");
                            continue;
                        }

                        // Perform calculation
                        result = operation switch
                        {
                            "+" => calculator.Add(num1, num2),
                            "-" => calculator.Subtract(num1, num2),
                            "*" => calculator.Multiply(num1, num2),
                            "/" => calculator.Divide(num1, num2),
                            _ => throw new InvalidOperationException("Unknown operation")
                        };

                        Console.WriteLine($"Result: {num1} {operation} {num2} = {result}");
                    }

                    Console.WriteLine();
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                    Console.WriteLine();
                }
            }

            Console.WriteLine("Thank you for using the calculator!");
        }

        private static bool ShouldExit(string? input)
        {
            return !string.IsNullOrWhiteSpace(input) && 
                   (input.Equals("quit", StringComparison.OrdinalIgnoreCase) || 
                    input.Equals("exit", StringComparison.OrdinalIgnoreCase));
        }
    }
}
