using System;
using System.Data;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите длину прямоугольника:");
        string a = Console.ReadLine();
        Console.WriteLine("Введите ширину прямоугольника:");
        string b = Console.ReadLine();
        if (!double.TryParse(a, out double length) ||
           !double.TryParse(b, out double width))
        {
            Console.WriteLine("Ошибка введите число корректно");
            return;
        }
        if (length <= 0 || width <= 0)
        {
            Console.WriteLine("длина и ширина должны быть положительными");
            return;
        }
        double perimetr = CalculatePerimeter(length, width);
        
        Console.WriteLine($"Периметр прямоугольника: {perimetr}");
        static double CalculatePerimeter(double length, double width)
    {
        return 2 * (length + width);
    }
   
    }  
}
    

