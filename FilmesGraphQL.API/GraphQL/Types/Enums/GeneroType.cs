using FilmesGraphQL.Domain.Models.Enums;

namespace FilmesGraphQL.API.GraphQL.Types.Enums
{
    public class GeneroType : EnumerationGraphType<Genero>
    {
        public GeneroType()
        {
            Name = "Genero";
            Description = "Representa os gêneros de filmes disponíveis.";
        }
    }
}
