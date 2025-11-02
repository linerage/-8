using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите число n (0–20): ");
        string input = Console.ReadLine();
        if (!int.TryParse(input, out int n))
        {
            Console.WriteLine("введите корректное число");
            return;
        }
        if (n < 0 || n > 20)
        {
            Console.WriteLine("число должно быть в радиусе 0–20");
            return;
        }
        long factorial = CalculateFactorial(n);

        Console.WriteLine($"Факториал {n}! = {factorial}");
    }
    static long CalculateFactorial(int n)
    {
        if (n == 0)
        {
            return 1;
        }
        long result = 1;
        for (int i = 1; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }
}