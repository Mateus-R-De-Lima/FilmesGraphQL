using FilmesGraphQL.Domain.Models.Enums;

namespace FilmesGraphQL.Domain.Models
{
    public class Filme
    {
        public uint Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public DateTime DataDeLancamento { get; set; }

        public ICollection<Avaliacao>? Avaliacoes { get; set; }

        public Genero Genero { get; set; }

    }
}
