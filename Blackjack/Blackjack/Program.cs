using System;
namespace Blackjack
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Välkommen till blackjack!");
                Random poängSlump = new Random();
                int alternativ = 0;
                string senasteVinnaren = "Ingen har vunnit ännu."; //Initiera till att ingen har vunnit.
                while (alternativ != 4)
                {
                    //Menyn visas i console
                    Console.WriteLine("Välj ett alternativ");
                    Console.WriteLine("1. Spela blackjack");
                    Console.WriteLine("2. Visa senaste vinnaren");
                    Console.WriteLine("3. Spelets regler");
                    Console.WriteLine("4. Avsluta programmet");
                    alternativ = int.Parse(Console.ReadLine()); //Läser in val
                    switch (alternativ)
                    {
                        case 1:
                            //Spelet börjar här
                            
                            //Pseudokod
                            /*
                             
                             
                             */
                            break;
                        case 2:
                            //Visar den senaste vinnaren
                            Console.WriteLine($"Senaste vinnaren: {senasteVinnaren}");
                            break;
                        case 3:
                            //Visar spelets regler
                            Console.WriteLine("Ditt mål är att tvinga datorn att få mer än 21 poäng.");
                            Console.WriteLine("Du får poäng genom att dra kort, varje kort har 1-10 poäng.");
                            Console.WriteLine("Om du får mer än 21 poäng har du förlorat.");
                            Console.WriteLine("Både du och datorn får två kort i början. Därefter får du");
                            Console.WriteLine("dra fler kort tills du är nöjd eller får över 21.");
                            Console.WriteLine("När du är färdig drar datorn kort till den har");
                            Console.WriteLine("mer poäng än dig eller över 21 poäng.");
                            break;
                        case 4:
                            //Gör ingenting
                            break;
                        default:
                            //Ogiltligt val så länge det finns ett nummer.
                            Console.WriteLine("Ogiltligt alternativ.");
                            break;
                    }
                    Console.WriteLine();
                }
                Console.WriteLine("Avslutar programmet...");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Fel: {e.Message}");
            }
        }
    }
}