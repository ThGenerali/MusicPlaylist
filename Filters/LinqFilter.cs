using Playlist.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Playlist.Filters
{
    internal class LinqFilter
    {
        public static void todosOsGeneros(List<Musica> musicas)
        {
            var todosOsGeneros = musicas
                .Select(generos => generos.Genero)
                .Distinct()
                .ToList();
            foreach (var genero in todosOsGeneros)
            {
                Console.WriteLine(genero);
            }
        }

        public static void ExibirArtistasPorGenero(List<Musica> musicas, string genero)
        {
            try
            {
                var artistasPorGenero = musicas
                .Where(musica => musica.Genero.Contains(genero)) // Where is a condition to select a specific list that matches the condition
                .Select(musica => musica.Artista)
                .Distinct()
                .ToList();
                Console.WriteLine($"Artistas do gênero {genero}:");
                foreach (var artista in artistasPorGenero)
                {
                    Console.WriteLine(artista);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }

        public static void ExibirMusicasDoArtista(List<Musica> musicas, string artista)
        {
            try
            {
                var musicasDoArtista = musicas
                    .Where(musica => musica.Artista.Contains(artista))
                    .Select(musica => musica.Nome)
                    .Distinct()
                    .ToList();
                Console.WriteLine($"Músicas do artista {artista}:");
                foreach (var musica in musicasDoArtista)
                {
                    Console.WriteLine(musica);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }
    }
}
