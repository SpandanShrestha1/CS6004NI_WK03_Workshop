using System;

namespace Task5
{
    class Operators
    {
        public void ForLoop()
        {
            Console.Write("Enter a number (N): ");
            int N = int.Parse(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
                sum += i;

            Console.WriteLine($"Sum from 1 to {N} = {sum}");
        }

        public void WhileLoop()
        {
            Console.WriteLine("\nWhile loop (skip multiples of 4, stop at 15):");
            int num = 1;

            while (num <= 20)
            {
                if (num == 15) break;
                if (num % 4 == 0)
                {
                    num++;
                    continue;
                }

                Console.WriteLine(num);
                num++;
            }
        }

        public void ForeachLoop()
        {
            Console.WriteLine("\nForeach loop (sum of array elements):");
            int[] arr = { 2, 4, 6, 8, 10 };
            int total = 0;

            foreach (int val in arr)
                total += val;

            Console.WriteLine($"Sum of array elements: {total}");
        }
    }
}