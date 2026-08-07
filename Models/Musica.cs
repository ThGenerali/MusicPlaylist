using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Playlist.Models
{
    internal class Musica
    {
        
        [JsonPropertyName("song")]
        public string Nome { get; set; }

        [JsonPropertyName("artist")]
        public string Artista { get; set; }

        [JsonPropertyName("duration_ms")]
        public int Duracao { get; set; }

        [JsonPropertyName("genre")]
        public string Genero { get; set; }

        public string DescricaoResumida =>
            $"A música {Nome} pertence à banda {Artista}";




        public void ExibirFichaTecnica()
        {
            Console.WriteLine(DescricaoResumida);
            Console.WriteLine($"Gênero: {Genero}");
            Console.WriteLine($"Duração: {Duracao}");
        }
    }
}
