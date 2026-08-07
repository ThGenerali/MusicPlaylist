using Playlist.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using Playlist;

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
            BandOptionsController.InitializeMusicas().Wait(); //Calling the InitializeMusicas method of the BandOptionsController class. The InitializeMusicas method initializes the list of music available in the application.

            var genre = BandOptionsController.GetAllGenre(); //Calling the GetAllGenre method of the BandOptionsController class. The GetAllGenre method returns a list of all genres available in the application.
            var artist = BandOptionsController.GetAllArtist(); //Calling the GetAllArtist method of the BandOptionsController class. The GetAllArtist method returns a sorted set of all artists available in the application.
            var artistByGenre = BandOptionsController.GetArtistByGenre("pop"); //Calling the GetArtistByGenre method of the BandOptionsController class. The GetArtistByGenre method returns a list of all artists available in the application for a specific genre.
            var musicByArtist = BandOptionsController.GetMusicByArtist("Post Malone"); //Calling the GetMusicByArtist method of the BandOptionsController class. The GetMusicByArtist method returns a list of all music available in the application for a specific artist.
            
            Console.WriteLine("Genres available: " + string.Join(", ", genre)); //Printing the list of genres available in the application.
            Console.WriteLine("Artists available: " + string.Join(", ", artist)); //Printing the sorted set of artists available in the application.
            Console.WriteLine("Artists available for the pop genre: " + string.Join(", ", artistByGenre)); //Printing the list of artists available in the application for the pop genre.
            Console.WriteLine("Music available for the artist Post Malone: " + string.Join(", ", musicByArtist)); //Printing the list of music available in the application for the artist Post Malone.

        }
    }
}