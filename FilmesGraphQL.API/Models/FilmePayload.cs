namespace FilmesGraphQL.API.Models
{
    public class FilmePayload
    {
        public Filme? Filme { get; set; }
        public IReadOnlyList<FilmeError> Errors { get; set; } = [];
        public bool Success => Errors.Count == 0;
    }
}
