using System;

namespace piu
{
    class Program
    {
        static void Main(string[] args)
        {
            double a, b, c;

            Console.WriteLine("Wprowadź a");
            a = Double.Parse(Console.ReadLine());
            Console.WriteLine("Wprowadź b");
            b = Double.Parse(Console.ReadLine());
            Console.WriteLine("Wprowadź c");
            c = Double.Parse(Console.ReadLine());

            double delta = b * b - 4 * a * c;

            if (delta > 0)
            {
                double x1 = (-b - Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b + Math.Sqrt(delta)) / (2 * a);
                Console.WriteLine($"x1={x1}, x2={x2}");
            } else if (delta == 0)
            {
                double x = (-b) / (2 * a);
                Console.WriteLine($"podwójny pierwiastek x={x}");
                
            } else
            {
                Console.WriteLine("brak rozwiązań");
            }
        }
    }
}
