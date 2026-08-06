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
        public Musica(Banda artista, string nome)
        {
            Artista = artista;
            Nome = nome;
        }
        [JsonPropertyName("song")]
        public string Nome { get; }

        [JsonPropertyName("artist")]
        public Banda Artista { get; }

        [JsonPropertyName("duration_ms")]
        public int Duracao { get; set; }

        [JsonPropertyName("genre")]
        public bool Genero { get; set; }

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
