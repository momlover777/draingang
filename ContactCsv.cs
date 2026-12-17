using System.IO;
using System.Text;

class ContactsCsv
{
    public static void Run()
    {
        Console.Write("Введите количество контактов: ");
        int n = Convert.ToInt32(Console.ReadLine());

        using (StreamWriter writer = new StreamWriter("contacts.csv", false, Encoding.UTF8))
        {
            writer.WriteLine("name;contact");

            for (int i = 0; i < n; i++)
            {
                Console.Write("Введите название контакта: ");
                string name = Console.ReadLine();

                Console.Write("Введите контакт: ");
                string contact = Console.ReadLine();

                writer.WriteLine($"{name};{contact}");
            }
        }

        Console.WriteLine("Контакты успешно записаны в файл contacts.csv");
    }
}