
using System;
class Program
{
    static void Main()
    {
        //Console.Write("Kolichestvo n: ");
        //int n = int.Parse(Console.ReadLine());

        int h = 0;
        for (int i = 1; i <= 10; i++)
        {
            int c = int.Parse(Console.ReadLine());
            if (c > 0)
                h++;
        }
        bool e = h <= 5;
        Console.WriteLine($"{h}, {e}");


    }
}