using System;

class Program
{
    static void Main()
    {
        int antalTarningar = 3;
        int sidor = 6;
        int[] tärningar = new int[antalTarningar];
        bool[] låsta = new bool[antalTarningar];

        Random rnd = new Random();

        while (true)
        {
            for (int i = 0; i < antalTarningar; i++)
            {
                if (!låsta[i])
                    tärningar[i] = rnd.Next(1, sidor + 1);
            }

            Console.WriteLine("Tärningarna:");
            for (int i = 0; i < antalTarningar; i++)
            {
                Console.WriteLine((i + 1) + ": " + tärningar[i] + (låsta[i] ? " (låst)" : ""));
            }

            bool allaLaska = true;
            foreach (bool b in låsta)
            {
                if (!b)
                {
                    allaLaska = false;
                    break;
                }
            }
            if (allaLaska)
            {
                Console.WriteLine("Alla tärningar är låsta. Spelet avslutas.");
                break;
            }

            Console.WriteLine("Skriv numren på tärningar som ska låsas (separera med mellanslag):");
            string input = Console.ReadLine();
            string[] delar = input.Split(' ');

            foreach (string d in delar)
            {
                if (int.TryParse(d, out int index))
                {
                    if (index >= 1 && index <= antalTarningar)
                        låsta[index - 1] = true;
                }
            }
        }
    }
}
