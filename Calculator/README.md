# Simple Calculator Console App

A simple .NET console application that performs basic arithmetic and trigonometric operations.

## Features

- Addition (+)
- Subtraction (-)
- Multiplication (*)
- Division (/)
- Trigonometric functions (sin, cos, tan)
- Support for both degrees and radians
- Input validation
- Division by zero protection
- User-friendly interface
- Graceful exit with 'quit' or 'exit' commands

## How to Run

1. Navigate to the Calculator directory:
   ```powershell
   cd Calculator
   ```

2. Build the application:
   ```powershell
   dotnet build
   ```

3. Run the application:
   ```powershell
   dotnet run
   ```

## Usage

### Arithmetic Operations
1. When prompted, enter the first number
2. Enter the operator (+, -, *, /)
3. Enter the second number
4. The result will be displayed

### Trigonometric Operations
1. When prompted, enter the angle value
2. Enter the trigonometric function (sin, cos, tan)
3. Choose angle unit: 'd' for degrees or 'r' for radians (defaults to degrees)
4. The result will be displayed

5. To exit, type 'quit' or 'exit' at any prompt

## Example

### Arithmetic Example
```
=== Simple Calculator ===
Supports: +, -, *, /, sin, cos, tan
Type 'quit' or 'exit' to close the application

Enter first number: 10
Enter operator (+, -, *, /, sin, cos, tan): *
Enter second number: 5
Result: 10 * 5 = 50
```

### Trigonometric Example
```
Enter first number: 30
Enter operator (+, -, *, /, sin, cos, tan): sin
Use degrees (d) or radians (r)? [default: degrees]: d
Result: sin(30 degrees) = 0.49999999999999994

Enter first number: 1.5708
Enter operator (+, -, *, /, sin, cos, tan): cos
Use degrees (d) or radians (r)? [default: degrees]: r
Result: cos(1.5708 radians) = -4.371139000186241E-08

Enter first number: exit
Thank you for using the calculator!
```

## Error Handling

- Invalid numbers: The app will prompt you to try again
- Invalid operators: Only +, -, *, /, sin, cos, tan are accepted
- Division by zero: Displays an error message and continues
- Invalid angle units: Defaults to degrees if not 'd' or 'r'
- Unexpected errors: Caught and displayed gracefully

## Project Structure

- `Program.cs`: Main application entry point and user interface
- `Calculator.cs`: Calculator class with arithmetic and trigonometric operations
- `Calculator.csproj`: Project configuration file