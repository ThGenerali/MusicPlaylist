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
            var todosOsGeneros = musicas.Select(generos => generos.Genero).Distinct().ToList();
            foreach (var genero in todosOsGeneros)
            {
                Console.WriteLine(genero);
            }
        }
    }
}
