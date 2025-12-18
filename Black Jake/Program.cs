using System;
namespace Black_Jack
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 0;

            while (x != 3)
            {
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine();
                Console.WriteLine("--Du kommer att köra Black Jack--");
                Console.WriteLine("1. Spela.");
                Console.WriteLine("2. Spel regler.");
                Console.WriteLine("3. Avsluta.");
                Console.WriteLine();
                int antalVinster = 0;
                int antalForluster = 0;
                int antalOavgjorda = 0;

                x = int.Parse(Console.ReadLine());
                Console.WriteLine();
                switch (x)
                {
                    case 1:

                        Random random = new Random();
                        bool spelaIgen = true;


                        Console.WriteLine("Välkommen till Blackjack!");

                        while (spelaIgen)
                        {
                            Console.Clear();
                            int spelarensTotal = 0;
                            int datornsTotal = 0;
                            bool spelareFortsätter = true;


                            spelarensTotal += random.Next(1, 12);
                            spelarensTotal += random.Next(1, 12);
                            datornsTotal += random.Next(1, 12);

                            while (spelareFortsätter)
                            {
                                Console.WriteLine("\n--- Statistik: Vinster:  " + antalVinster + " Förluster: " + antalForluster + " ---");
                                Console.WriteLine("Din total: " + spelarensTotal);
                                Console.WriteLine("Datorns synliga kort: " + datornsTotal);

                                if (spelarensTotal > 21)
                                {
                                    Console.WriteLine("Du fick över 21!");
                                    spelareFortsätter = false;
                                    break;
                                }

                                Console.Write("Vill du ha ett till kort? (j/n): ");
                                string val = Console.ReadLine().ToLower();

                                switch (val)
                                {
                                    case "j":
                                        int nyttKort = random.Next(1, 12);
                                        spelarensTotal += nyttKort;
                                        Console.WriteLine($"Du drog: {nyttKort}");
                                        break;
                                    case "n":
                                        spelareFortsätter = false;
                                        break;
                                    default:
                                        Console.WriteLine("Välj j eller n.");
                                        break;
                                }
                            }

                            if (spelarensTotal > 21)
                            {
                                antalForluster++;
                                Console.WriteLine("Datorn vinner rundan.");
                            }
                            else
                            {
                                Console.WriteLine("\nDatorn drar kort...");
                                while (datornsTotal < 17)
                                {
                                    datornsTotal += random.Next(1, 12);
                                }

                                Console.WriteLine("Slutställning - Dig: " + spelarensTotal + "| Datorn: " + datornsTotal);

                                if (datornsTotal > 21 || spelarensTotal > datornsTotal)
                                {
                                    Console.WriteLine("Grattis! Du vann!");
                                    antalVinster++;
                                }
                                else if (spelarensTotal == datornsTotal)
                                {
                                    Console.WriteLine("Det blev oavgjort!");
                                    antalOavgjorda++;
                                }
                                else
                                {
                                    Console.WriteLine("Datorn vann.");
                                    antalForluster++;
                                }
                            }

                            Console.WriteLine("\nTOTAL POÄNG: " + antalVinster + " vinster, " + antalForluster + " förluster.");
                            Console.Write("Spela igen? (j/n): ");

                            string spelaMerSvar = Console.ReadLine().ToLower();
                            if (spelaMerSvar != "j")
                            {
                                spelaIgen = false;
                            }
                        }

                        Console.WriteLine("\nTOTAL POÄNG: " + antalVinster + " vinster, " + antalForluster + " förluster.");
                        Console.WriteLine("Tack för att du spelade!");



                        break;

                    case 2:
                        Console.WriteLine("");
                        Console.WriteLine("Black Jack går ut på att man ska nå 21 eller komma nåra.");
                        Console.WriteLine("Du kommer att få ett kort som kan ha ett värde från 1 - 11.");
                        Console.WriteLine("Ett ess räknas som en etta eller en elva.");
                        Console.WriteLine("Om spelledaren går över 21 så viner du om ditt värde är under 21");
                        Console.WriteLine("Om du går över 21 förlorar du.");
                        Console.WriteLine("Om spelledaren har samma eller högre värde förlorar du.");
                        Console.WriteLine("");
                        break;
                }
            }
        }
    }
}

