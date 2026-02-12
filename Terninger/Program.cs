namespace Terninger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string terning = "";

            while (terning.ToLower() != "s")
            {

                Console.BackgroundColor = ConsoleColor.Blue;
                Console.Clear();

                Console.SetCursorPosition(15, 0);
                Console.WriteLine("Terningen ( tryk enter for at spille med)  ");
                Console.ReadKey();
                Console.Clear();

                Random random = new Random();
                int dice1 = random.Next(0, 7);




                if (dice1 == 1)
                {
                    Console.WriteLine("Du slog 1 \n");
                }

                else if (dice1 == 2)
                {
                    Console.WriteLine("Du slog 2  \n");

                }
                else if (dice1 == 3)
                {
                    Console.WriteLine("Du slog 3  \n");

                }
                else if (dice1 == 4)
                {
                    Console.WriteLine("Du slog 4  \n");

                }
                else if (dice1 == 5)
                {
                    Console.WriteLine("Du slog 5  \n");

                }
                else if (dice1 == 6)
                {
                    Console.WriteLine("Du slog 6  \n");

                }

                Console.WriteLine("Tryk på enter for at prøv igen eller n for at afslutte.\n");
                terning = Console.ReadLine();


            }
        }
    }
}
