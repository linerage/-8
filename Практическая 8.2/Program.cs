using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите строку: ");
        string String = Console.ReadLine();

        Console.Write("Введите минимальную длину: ");
        string min = Console.ReadLine();

        if (string.IsNullOrEmpty(String))
        {
            Console.WriteLine("Ошибка: строка пуста или null.");
            return;
        }
        if (!int.TryParse(min, out int min2))
        {
            Console.WriteLine("Ошибка: введите корректное число для минимальной длины.");
            return;
        }
        if (min2 <= 0)
        {
            Console.WriteLine("Ошибка: минимальная длина должна быть положительным числом.");
            return;
        }
        bool isLongEnough = IsStringLongEnough(String, min2);

        if (isLongEnough)
        {
            Console.WriteLine($"Строка '{String}' достаточно длинная.");
        }
        else
        {
            Console.WriteLine($"Строка '{String}' слишком короткая.");
        }
    }
    static bool IsStringLongEnough(string text, int min2)
    {
        return text.Length >= min2;
    }
}