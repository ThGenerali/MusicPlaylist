using Playlist.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
namespace Playlist
{
    internal class BandOptionsController
    {
        private static List<Musica> musicas = new List<Musica>();
        public static async Task InitializeMusicas()
        {
            using HttpClient client = new HttpClient();
            string response = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
            musicas = JsonSerializer.Deserialize<List<Musica>>(response)!;
        }

        public static List<string> GetAllGenre()
        {
            List<string> genres = (from m in musicas
                         select m.Genero)
                         .Distinct()
                         .ToList();           
            return genres;
        }

        public static SortedSet<string> GetAllArtist()
        {
            List<string> artists = (from m in musicas
                                         select m.Artista)
                                         .Distinct()
                                         .ToList();
            return new SortedSet<string>(artists);
        }

        public static List<string> GetArtistByGenre(string genre)
        {
            List<string> artists = (from m in musicas
                                    where m.Genero == genre
                                    select m.Artista)
                                    .Distinct()
                                    .ToList();
            return artists;
        }

        public static List<string> GetMusicByArtist(string artist)
        {
            List<string> musicasByArtist = (from m in musicas
                                    where m.Artista == artist
                                    select m.Nome)
                                    .Distinct()
                                    .ToList();
            return musicasByArtist;
        }
        public static void RateABand()
        {
            Console.WriteLine("Rate a Band");
            Console.WriteLine("Which band do you want to rate?");
            string bandName = Console.ReadLine();
            if (Program.registeredBands.ContainsKey(bandName)) //Check if the band name exists in the dictionary. The .ContainsKey() method returns true if the key exists in the dictionary, otherwise it returns false.
            {
                Console.WriteLine($"You chose to rate the band {bandName}. Please enter a rating between 1 and 5:");
                int rating = int.Parse(Console.ReadLine()!);
                if (rating >= 1 && rating <= 5) //Check if the rating is between 1 and 5
                {
                    Program.registeredBands[bandName].Add(rating); //Add the rating to the list of ratings for the band name in the dictionary
                    Console.WriteLine($"You rated the band {bandName} with a {rating}.");
                }
                else
                {
                    Console.WriteLine("Invalid rating. Please enter a number between 1 and 5.");
                }
            }
            else
            {
                Console.WriteLine($"The band {bandName} is not registered. Please register the band first.");
                
                
            }
            Thread.Sleep(2000);
            Console.Clear();
        }

        public static void ShowAverageRating()
        {
            Console.WriteLine("Average Rating of a Band");
            Console.WriteLine("Which band do you want to see the average rating?");
            string bandName = Console.ReadLine();
            if (Program.registeredBands.ContainsKey(bandName))
            {
                int sum = 0;
                foreach (int rating in Program.registeredBands[bandName])
                {
                    sum += rating;
                }
                int average = sum / Program.registeredBands[bandName].Count;
                Console.WriteLine($"The average rating of the band {bandName} is {average}.");
            }
            else
            {
                Console.WriteLine($"The band {bandName} is not registered.");
            }
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey(); 
            Console.Clear();
        }
    }
}
