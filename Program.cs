using Playlist.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Playlist
{
    internal class Program //The Program class is the main class of the application. It contains the Main method, which is the entry point of the application.
                           //the internal access modifier means that the class is accessible only within the same assembly. In this case, the Program class is accessible only within the Playlist namespace.
    {
        //We will change the list into a Dictionary.
        public static Dictionary<string, List<int>> registeredBands = new Dictionary<string, List<int>>(); //Explaining the dictionary structure: The key is the band name (string) and the value is a list of ratings (List<int>).
                                                                                             //A dictionary is a collection of key-value pairs, where each key is unique and maps to a value. In this case, the key is the band name (string) and the value is a list of ratings (List<int>).
        static void Main(string[] args) //The Main method is the entry point of the application. It is called when the application is started. The string[] args parameter is an array of strings that contains the command-line arguments passed to the application.
        {
            PrintWelcomeMessage();
            PrintMenuOptions();
        }


        //List<string> bandList = new List<string>();

//        static void PrintWelcomeMessage()
//        {
//            //This @(verbatim literal) let us write the way as we can see
//            Console.WriteLine(@"
       
//█▀ █▀█ █░█ █▄░█ █▀▄ █▀   █▀▀ █▀█ █▀█ █▀▄
//▄█ █▄█ █▄█ █░▀█ █▄▀ ▄█   █▄█ █▄█ █▄█ █▄▀
//");
//        }
        public static void PrintMenuOptions()
        {
            Console.WriteLine(@"
What would you like to do?

1 to register a band
2 to show all bands
3 to rate a band
4 to show the average of a band
0 to exit");

            Console.Write("\nPleas select an option: ");
            int ChoosenOption = int.Parse(Console.ReadLine()!); //You use the ! symbol to express that there isnt an null option.

            switch (ChoosenOption)
            {
                case 1:
                    Console.Clear();
                    BandOptionsController.BandRegister();
                    break;
                case 2:
                    Console.Clear();
                    BandOptionsController.ShowAllBands();
                    break;
                case 3:
                    Console.Clear();
                    BandOptionsController.RateABand();
                    break;
                case 4:
                    Console.Clear();
                    BandOptionsController.ShowAverageRating();
                    break;
                case 0:
                    Console.WriteLine("You choose the option " + ChoosenOption);
                    break;
                default:
                    Console.WriteLine("Invalid Option");
                    break;
            }
        }
        
    }
}