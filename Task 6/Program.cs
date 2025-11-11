using System;

namespace Task6
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== TRY–CATCH–FINALLY DEMO ===");

            try
            {
                Console.Write("Enter a number: ");
                int num = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"You entered: {num}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format!");
            }
            finally
            {
                Console.WriteLine("Number input section executed.\n");
            }

            try
            {
                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                if (password.Length < 6)
                    throw new Exception("Password must be at least 6 characters long.");

                Console.WriteLine("Password accepted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Password validation section executed.\n");
            }

            Console.WriteLine("✅ Program executed successfully!");
        }
    }
}