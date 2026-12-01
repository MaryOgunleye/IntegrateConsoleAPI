using System;
using System.Threading.Tasks;
using static IntegrateConsoleAPI.ApiIPIntegrator;

namespace IntegrateConsoleAPI
{
    internal class Program
    {
        static async Task Main(string[] args)

        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("AGIFY AGE GUESSER");
            Console.WriteLine("DO YOU NEED A CALCULATED AGE ESTIMATION? OR ARE SIMPLY JUST CURIOUS ABOUT YOUR PROBABLE AGE?");

            while (true)
            {   //loop the application to enable multiple GET requests 
                Console.WriteLine("\nTELL ME YOUR NAME (or press 'q' then enter to quit):");
                string yourname = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(yourname))
                   
                {  //error handling to ensure smooth experience 
                    Console.WriteLine(" Please enter a valid name.");
                    continue;
                }

                if (yourname.Trim().ToLower() == "q")
                {
                    Console.WriteLine(" Sad to see you go!");
                    break;
                }

                await ApiIntegrator.Connect(yourname);
                Console.WriteLine();

                await ApiIPIntegrator.Connect(yourname);
                Console.WriteLine();

                await ApiLogger.DownloadFile("https://api.aruljohn.com/ip", "mary");
             
            }
        }
    }
}

