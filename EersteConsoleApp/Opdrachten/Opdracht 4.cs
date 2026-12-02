using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Opdracht_4
{
    public void Start()
    {
        Console.WriteLine("Hoe oud ben jij?");
        int leeftijd = int.Parse(Console.ReadLine());
        Console.WriteLine("Je bent " + leeftijd + " jaar oud, toch? \n");

        //Stemmen check

        if (leeftijd < 18)
        {
            Console.WriteLine("Je bent nog niet oud genoeg om te stemmen.");
        }
        else Console.WriteLine("Je bent oud genoeg om te stemmen.");

        // feitjes ofzo

        int geboortejaar = 2026 - leeftijd;

        Console.WriteLine("\nMaar wist jij dat:");

        Console.WriteLine($"\nJe geboren bent in {geboortejaar}. (Als je al jarig bent geweest dit jaar, anders is het {geboortejaar - 1})");

        if(leeftijd >= 21)
        {
            Console.WriteLine("\nEn dat jij in de Verenigde Staten mag drinken?");
        }
        else Console.WriteLine($"\nEn dat jij in de Verenigde Staten nog niet mag drinken? Nog {21 - leeftijd} jaartje(s).");

        if(geboortejaar < 1945)
        {
            Console.WriteLine("\nEn dat jij zelfs nog ouder bent dan de magnetron?");
        }
        else if(geboortejaar == 1945)
        {
            Console.WriteLine("\nEn dat jij zelfs net zo oud ben als de magnetron?");
        }
        else Console.WriteLine($"\nEn dat jij {geboortejaar - 1945} jaar jonger bent dan de magnetron?");



    }   
}

