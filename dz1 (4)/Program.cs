using System;
using System.Threading;

class Program
{
    static object consoleLock = new object();
    static Random random = new Random();

    static void Main()
    {
        Console.Write("Введіть кількість прогрес-барів: ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Некоректне число.");
            return;
        }

        Console.Clear();
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine();
        }

        Thread[] threads = new Thread[count];

        for (int i = 0; i < count; i++)
        {
            int index = i; 
            threads[i] = new Thread(() => RunProgressBar(index));
            threads[i].Start();
        }

        foreach (var t in threads)
            t.Join();

        Console.SetCursorPosition(0, count + 1);
        Console.WriteLine("Всі прогрес-бари завершені.");
    }

    static void RunProgressBar(int line)
    {
        int length = 30; 
        int progress = 0;

        ConsoleColor[] colors = new ConsoleColor[]
        {
            ConsoleColor.Red, ConsoleColor.Green, ConsoleColor.Yellow,
            ConsoleColor.Blue, ConsoleColor.Cyan, ConsoleColor.Magenta
        };
        ConsoleColor color = colors[random.Next(colors.Length)];

        while (progress < length)
        {
            int step = random.Next(1, 4);

            progress += step;
            if (progress > length) progress = length;

            lock (consoleLock)
            {
                Console.SetCursorPosition(0, line);
                Console.ForegroundColor = color;

                Console.Write($"[{new string('#', progress)}{new string('-', length - progress)}]");

                Console.ResetColor();
            }

            Thread.Sleep(random.Next(100, 400)); 
        }
    }
}
