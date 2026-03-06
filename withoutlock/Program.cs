using System;
using System.Threading;

class Program
{
    static int counter = 0;

    static void Main()
    {
        for (int i = 0; i < 5; i++)
        {
            new Thread(Increment).Start();
        }

        Console.ReadLine();
        Console.WriteLine(counter);
    }

    static void Increment()
    {
        for (int i = 0; i < 100000; i++)
        {
            counter++;
        }
    }
}