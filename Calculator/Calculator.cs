using System;

namespace Calculator
{
    /// <summary>
    /// A simple calculator class that performs basic arithmetic and trigonometric operations
    /// </summary>
    public class SimpleCalculator
    {
        /// <summary>
        /// Adds two numbers
        /// </summary>
        /// <param name="a">First number</param>
        /// <param name="b">Second number</param>
        /// <returns>Sum of the two numbers</returns>
        public double Add(double a, double b)
        {
            return a + b;
        }

        /// <summary>
        /// Subtracts the second number from the first
        /// </summary>
        /// <param name="a">First number</param>
        /// <param name="b">Second number</param>
        /// <returns>Difference of the two numbers</returns>
        public double Subtract(double a, double b)
        {
            return a - b;
        }

        /// <summary>
        /// Multiplies two numbers
        /// </summary>
        /// <param name="a">First number</param>
        /// <param name="b">Second number</param>
        /// <returns>Product of the two numbers</returns>
        public double Multiply(double a, double b)
        {
            return a * b;
        }

        /// <summary>
        /// Divides the first number by the second
        /// </summary>
        /// <param name="a">Dividend</param>
        /// <param name="b">Divisor</param>
        /// <returns>Quotient of the division</returns>
        /// <exception cref="DivideByZeroException">Thrown when divisor is zero</exception>
        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero!");
            }
            return a / b;
        }

        /// <summary>
        /// Calculates the sine of an angle
        /// </summary>
        /// <param name="angleInRadians">Angle in radians</param>
        /// <returns>Sine of the angle</returns>
        public double Sin(double angleInRadians)
        {
            return Math.Sin(angleInRadians);
        }

        /// <summary>
        /// Calculates the cosine of an angle
        /// </summary>
        /// <param name="angleInRadians">Angle in radians</param>
        /// <returns>Cosine of the angle</returns>
        public double Cos(double angleInRadians)
        {
            return Math.Cos(angleInRadians);
        }

        /// <summary>
        /// Calculates the tangent of an angle
        /// </summary>
        /// <param name="angleInRadians">Angle in radians</param>
        /// <returns>Tangent of the angle</returns>
        public double Tan(double angleInRadians)
        {
            return Math.Tan(angleInRadians);
        }

        /// <summary>
        /// Converts degrees to radians
        /// </summary>
        /// <param name="degrees">Angle in degrees</param>
        /// <returns>Angle in radians</returns>
        public double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }

        /// <summary>
        /// Converts radians to degrees
        /// </summary>
        /// <param name="radians">Angle in radians</param>
        /// <returns>Angle in degrees</returns>
        public double RadiansToDegrees(double radians)
        {
            return radians * 180.0 / Math.PI;
        }
    }
}