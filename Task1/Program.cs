using System;

namespace CS6004NI_WK03_Workshop
{
    class Program
    {
        static void Main()
        {
            // Create object of Operators class
            Operators op = new Operators();

            // Call all methods
            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);
            op.OddEvenFinder(9);
        }
    }
}