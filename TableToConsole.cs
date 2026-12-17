class TableToConsole
{
    public static void Run()
    {
        string fileName = "table.csv";

        if (!File.Exists(fileName))
        {
            Console.WriteLine("Файл table.csv не найден.");
            return;
        }

        string[] lines = File.ReadAllLines(fileName);

        foreach (string line in lines)
        {
            string[] values = line.Split(';');

            foreach (string value in values)
            {
                Console.Write(value.PadRight(22));
            }

            Console.WriteLine();
        }
    }
}