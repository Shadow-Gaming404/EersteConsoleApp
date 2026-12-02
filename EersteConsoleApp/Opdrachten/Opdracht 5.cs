using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Opdracht_5
{

    int GekozenNummer;
    public void Start()
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("\n De tafel van 5:");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"5 x {i} = {5 * i}");
        }

        Console.Write("\n Voer een heel getal in: ");
        GekozenNummer = int.Parse(Console.ReadLine());

        Console.WriteLine($"\n De tafel van {GekozenNummer}:");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{GekozenNummer} x {i} = {GekozenNummer * i}");
        }
    }
}

