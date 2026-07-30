namespace FilmesGraphQL.Domain.Models
{
    public class Avaliacao
    {
        public uint Id { get; set; }

        public int Nota { get; set; }

        public string Comentario { get; set; } = string.Empty;

        public DateTime DataDoComentario { get; set; }

        public uint FilmeId { get; set; }

        public Filme Filme { get; set; } = null!;
    }
}
