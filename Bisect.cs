using System;
namespace BisectMethod
{
    class Program
    {
        static void Main()
        {
            // Функція f(x) = x^2 - 2
            double f(double x) => x * x - 2;
            double a = 0, b = 2;   // Початковий інтервал
            double tol = 0.0001;   // Точність
            double c = 0;
            int iter = 0;
            while ((b - a) / 2 > tol)
            {
                c = (a + b) / 2;
                if (f(c) == 0.0)
                    break;
                if (f(a) * f(c) < 0)
                    b = c;
                else
                    a = c;
                iter++;
            }
            Console.WriteLine("Корінь: {0}", c);
            Console.WriteLine("Кількість ітерацій: {0}", iter);
            Console.WriteLine("\nPress <ENTER>");
            Console.ReadLine();
        }
    }
}
