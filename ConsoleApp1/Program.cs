
using System;

namespace Övning1
    //koden frågar om ditt namn och ålden, skriver du under 18 då måste du skriva igen.
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Skriv ditt namn:");

            string namn = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Välkommen " + namn + "!");

            Console.ResetColor();

            int alder = 0;

            for (int i = 0; i < 3; i++)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Hur gammal är du?");

                Console.ResetColor();

                alder = int.Parse(Console.ReadLine());

                if (alder < 18)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Tyvärr, du är för ung.");
                    Console.WriteLine("Lycka till nästa gång!");

                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Grattis " + namn + "!");
                    Console.WriteLine("Du är gammal nog!!");

                    Console.ResetColor();

                    break;
                }
            }
        }
    }
}
