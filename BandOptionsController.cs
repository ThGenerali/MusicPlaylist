using Playlist.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
//We will use the HttpClient class to make a request to the API and get the JSON data. We will use the GetStringAsync method to get the JSON data as a string. We will use the await keyword to wait for the response from the API. We will use a try-catch block to handle any exceptions that may occur during the request.
using (HttpClient client = new HttpClient())
{
    try
    {
        string respost = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json")!;
        var musicas = JsonSerializer.Deserialize<List<Musica>>(respost);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ocorreu um erro ao fazer a requisição: {ex.Message}");
    }
}
namespace Playlist
{
    internal class BandOptionsController
    {
        public static void SearcMusic()
        {
            Console.Clear();
            Console.WriteLine("Which band do you want to register?");
            string bandName = Console.ReadLine();
            Program.registeredBands.Add(bandName, new List<int>()); //Add the band name as a key and an empty list of ratings as the value in the dictionary
            Console.WriteLine($"the band {bandName} was registered successfully!");
            Thread.Sleep(2000); //Wait 2 seconds before returning to the menu
            Console.Clear();
            Program.PrintMenuOptions();
        }

        public static void ShowAllBands()
        {
            Console.Clear();
            Console.WriteLine("List of registered bands:");
            //We have to get the bands names' keys in the dictionary. We can use the Keys property of the dictionary to get the list of keys (band names).
            //In the for loop , we will iterate through the keys and print each band name. We will use the index of the loop to display the band number (i + 1) and the band name (registeredBands[i]).
            for (int i = 0; i < Program.registeredBands.Keys.Count; i++) //We use registeredBands.Keys.Count to get the number of registered bands in the dictionary.
            {
                Console.WriteLine($"Band {i + 1}: {Program.registeredBands.Keys.ElementAt(i)}"); //We use registeredBands.Keys.ElementAt(i) to get the band name at the index i in the list of keys.

            }
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey(); //Wait for the user to press a key before returning to the menu
            Console.Clear();
            Program.PrintMenuOptions();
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
            Program.PrintMenuOptions();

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
            Program.PrintMenuOptions();
        }
    }
}
