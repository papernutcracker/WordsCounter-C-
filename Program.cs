using System;
using System.Diagnostics;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length >= 2)
        {
            string filePath = args[0];
            string searchWord = args[1];

            string text = File.ReadAllText(filePath);
            int count = text.Split(new[] { searchWord }, StringSplitOptions.None).Length - 1;

            Console.WriteLine($"Слово '{searchWord}' зустрічається у файлі {count} раз(ів).");
            Console.ReadLine();
            return;
        }

        Console.Write("Вкажіть шлях до файлу: ");
        string file = Console.ReadLine();

        Console.Write("Вкажіть слово для пошуку: ");
        string word = Console.ReadLine();

        Process.Start(Environment.ProcessPath, $"\"{file}\" \"{word}\"");
    }
}
