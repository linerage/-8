using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите число: ");
        string number = Console.ReadLine();

        Console.Write("Введите величину увеличения: ");
        string increment = Console.ReadLine();


        if (!int.TryParse(number, out int number2))
        {
            Console.WriteLine("Введите корректное значение ");
            return;
        }
        if (!int.TryParse(increment, out int increment2))
        {
            Console.WriteLine("введите корректное число для величины увеличения");
            return;
        }


        if (increment2 < 0)
        {
            Console.WriteLine("величина отрицательна ");
            return;
        }

   
        Console.WriteLine($"До увеличения: {number}");

        IncreaseNumber(ref number2, increment2);


        Console.WriteLine($"После увеличения: {number2}");
    }

    static void IncreaseNumber(ref int number, int increment)
    {
        number += increment;
    }
}