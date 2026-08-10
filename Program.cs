using Playlist.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using Playlist;
using Playlist.Filters;
using (HttpClient client = new HttpClient())
{
    try
    {
        string resposta = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        var musicas = JsonSerializer.Deserialize<List<Musica>>(resposta)!;
        //LinqFilter.todosOsGeneros(musicas);
        //Console.WriteLine("\n");
        //LinqOrder.ExibirListaDeArtistasOrdenada(musicas);
        //Console.WriteLine("\n");
        //LinqFilter.ExibirArtistasPorGenero(musicas, "Rock");
        //Console.WriteLine("\n");
        LinqFilter.ExibirMusicasDoArtista(musicas, "Queen");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ocorreu um erro: {ex.Message}");
    }
}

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
            
        }
    }
}