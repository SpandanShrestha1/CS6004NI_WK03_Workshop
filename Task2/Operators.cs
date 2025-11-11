using System;

namespace task2
{
    class Operators
    {
        public void PerformNullChecks()
        {
            string username = null;

            // Ternary
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Null-coalescing
            Console.WriteLine(username ?? "Username is not available");

            // Null-coalescing assignment
            username ??= "DefaultUser";
            Console.WriteLine($"Updated Username: {username}");
        }
    }
}