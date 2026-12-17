using System;using System.IO;
using System.Text;

class CsvConverter
{
    public static void Run()
    {
        Console.Write("Введите имя исходного CSV-файла: ");
        string inputFile = Console.ReadLine();

        if (!File.Exists(inputFile))
        {
            Console.WriteLine("Файл не найден.");
            return;
        }

        Console.WriteLine("Выберите новую кодировку:");
        Console.WriteLine("1. UTF-8");
        Console.WriteLine("2. Unicode");
        Console.WriteLine("3. ASCII");
        Console.Write("Ваш выбор: ");

        string choice = Console.ReadLine();

        Encoding newEncoding;

        switch (choice)
        {
            case "1":
                newEncoding = Encoding.UTF8;
                break;

            case "2":
                newEncoding = Encoding.Unicode;
                break;

            case "3":
                newEncoding = Encoding.ASCII;
                break;

            default:
                Console.WriteLine("Неверный выбор кодировки.");
                return;
        }

        Console.Write("Введите новый разделитель: ");
        string separator = Console.ReadLine();

        if (string.IsNullOrEmpty(separator) || separator.Length != 1)
        {
            Console.WriteLine("Разделитель должен состоять из одного символа.");
            return;
        }

        Console.Write("Введите имя нового файла: ");
        string outputFile = Console.ReadLine();

        string[] lines = File.ReadAllLines(inputFile, Encoding.UTF8);

        using (StreamWriter writer = new StreamWriter(outputFile, false, newEncoding))
        {
            foreach (string line in lines)
            {
                writer.WriteLine(line.Replace(';', separator[0]));
            }
        }

        Console.WriteLine("Файл успешно преобразован.");
    }
}