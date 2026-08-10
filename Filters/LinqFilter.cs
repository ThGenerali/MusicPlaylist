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
                .Where(musica => musica.Genero.Contains(genero))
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
    }
}
