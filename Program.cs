using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("Лабораторная работа 2");
            Console.WriteLine("1. Запись контактов в CSV-файл");
            Console.WriteLine("2. Вывод таблицы на консоль");
            Console.WriteLine("3. Изменение CSV-файла");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите задание: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ContactsCsv.Run();
                    break;

                case "2":
                    TableToConsole.Run();
                    break;

                case "3":
                    CsvConverter.Run();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }

            Console.WriteLine();
        }
    }
}