using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Opdracht_6
{
    Random rnd = new Random();

    bool Input;
    bool playing = true;

    public void Start()
    {
        int RandomNumber = rnd.Next(1, 1000000000);

        Console.WriteLine("Please write a number inbetween 1 and 1 billion");

        int NumberInput = int.Parse(Console.ReadLine());
        
        if (NumberInput <= 0 || NumberInput > 1000000000) { Console.WriteLine("Very funny, dipass"); }

        else
        {
            while (playing)
            {
                if (Input) { Console.WriteLine("---Please put in a number again"); 
                    NumberInput = int.Parse(Console.ReadLine()); 
                    Input = false;
                }

                NumberInput -= RandomNumber;

                if (NumberInput < 0 && NumberInput != 0) { NumberInput *= -1; Console.WriteLine("->Hoger<-"); }
                else if (NumberInput != 0) Console.WriteLine("->Lager<-");

                if (NumberInput == 0) { Console.WriteLine(">>Goed gedaan, hier heb je een sticker!<<"); }
                else
                {
                    if (NumberInput <= 10 && NumberInput != 0) { Console.WriteLine(">>Je zou niet meer dichterbij kunnen zitten! (binnen 10)"); }
                    else if (NumberInput <= 100 && NumberInput != 0) { Console.WriteLine(">>Super dichtbij! (binnen 100)"); }
                    else if (NumberInput <= 1000 && NumberInput != 0) { Console.WriteLine(">>Heel erg dichtbij! (binnen 1 duizend)"); }
                    else if (NumberInput <= 10000 && NumberInput != 0) { Console.WriteLine(">>Erg dichtbij. (binnen 10 duizend)"); }
                    else if (NumberInput <= 100000 && NumberInput != 0) { Console.WriteLine(">>Redelijk dichtbij. (binnen 100 duizend)"); }
                    else if (NumberInput <= 1000000 && NumberInput != 0) { Console.WriteLine(">>Niet erg dichtbij, maar ook niet verweg. (binnen 1 miljoen)"); }
                    else if (NumberInput <= 10000000 && NumberInput != 0) { Console.WriteLine(">>We komen wat dichterbij. (binnen 10 miljoen)"); }
                    else if (NumberInput <= 100000000 && NumberInput != 0) { Console.WriteLine(">>Niet eens een klein beetje dichtbij. (binnen 100 miljoen)"); }
                    else if (NumberInput <= 1000000000 && NumberInput != 0) { Console.WriteLine(">>Je kan niet verder weg zitten. (binnen 1 biljoen)"); }

                    Input = true;
                }
            }
        }
    }
}

