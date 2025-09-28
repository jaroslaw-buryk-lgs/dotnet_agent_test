# Simple Calculator Console App

A simple .NET console application that performs basic arithmetic operations.

## Features

- Addition (+)
- Subtraction (-)
- Multiplication (*)
- Division (/)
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

1. When prompted, enter the first number
2. Enter the operator (+, -, *, /)
3. Enter the second number
4. The result will be displayed
5. To exit, type 'quit' or 'exit' at any prompt

## Example

```
=== Simple Calculator ===
Supports: +, -, *, /
Type 'quit' or 'exit' to close the application

Enter first number: 10
Enter operator (+, -, *, /): *
Enter second number: 5
Result: 10 * 5 = 50

Enter first number: exit
Thank you for using the calculator!
```

## Error Handling

- Invalid numbers: The app will prompt you to try again
- Invalid operators: Only +, -, *, / are accepted
- Division by zero: Displays an error message and continues
- Unexpected errors: Caught and displayed gracefully

## Project Structure

- `Program.cs`: Main application entry point and user interface
- `Calculator.cs`: Calculator class with the four basic operations
- `Calculator.csproj`: Project configuration file