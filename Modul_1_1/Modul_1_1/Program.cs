using System;
using System.IO;

class Program
{
    // Делегат для одного рядка
    delegate string TextOperation(string text);

    static void Main()
    {
        string inputFile = "textPD24.txt";
        string outputFile = "resultPD24.txt";

        // очищаємо файл результату
        File.WriteAllText(outputFile, "");

        // 3 виклики як вимагається
        ProcessFile(inputFile, outputFile, ToUpperCase);
        ProcessFile(inputFile, outputFile, CountCharacters);
        ProcessFile(inputFile, outputFile, CountWords);

        Console.WriteLine("Готово!");
    }

    // Метод обробки
    static void ProcessFile(string input, string output, TextOperation operation)
    {
        string[] lines = File.ReadAllLines(input);

        using (StreamWriter writer = new StreamWriter(output, true))
        {
            foreach (string line in lines)
            {
                string result = operation(line);
                writer.WriteLine(result);
            }
            writer.WriteLine("-----"); // розділення результатів
        }
    }

    // 1. UPPERCASE
    static string ToUpperCase(string text)
    {
        return text.ToUpper();
    }

    // 2. Кількість символів у рядку
    static string CountCharacters(string text)
    {
        return $"Символів у рядку: {text.Length}";
    }

    // 3. Кількість слів у рядку
    static string CountWords(string text)
    {
        int count = text.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
        return $"Слів у рядку: {count}";
    }
}