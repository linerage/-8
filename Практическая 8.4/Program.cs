using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите строку: ");
        string String = Console.ReadLine();


        bool success = SplitIntoWords(String, out string fWord, out int wordC);
 
        if (success)
        {
            Console.WriteLine($"Первое слово: {fWord}");
            Console.WriteLine($"Количество слов: {wordC}");
        }
        else
        {
            Console.WriteLine("строка пуста ");
        }
    }
    static bool SplitIntoWords(string text, out string fWord, out int wordC)
    {
        fWord = "";
        wordC = 0;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }
        string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            return false;
        }
        fWord = words[0];
        wordC = words.Length;
        return true;
    }
}