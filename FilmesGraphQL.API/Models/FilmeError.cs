namespace FilmesGraphQL.API.Models
{
    public class FilmeError
    {
        public string Message { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Field { get; set; }
    }
}
