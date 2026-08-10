using Playlist.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Playlist.Filters
{
    internal class LinqOrder
    {
        public static void ExibirListaDeArtistasOrdenada(List<Musica> musicas)
        {
            var artistasOrdenados = musicas
                .OrderBy(musica => musica.Artista)
                .Select(musica => musica.Artista)
                .Distinct()
                .ToList();

            Console.WriteLine("Lista de artistas ordenada:");
            foreach (var artista in artistasOrdenados)
            {
                Console.WriteLine(artista);
            }
        }
    }
}
