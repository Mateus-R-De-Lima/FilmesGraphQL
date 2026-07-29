using FilmesGraphQL.API.GraphQL.Mutations;
using FilmesGraphQL.API.GraphQL.Queries;

namespace FilmesGraphQL.API.GraphQL
{
    public class FilmeSchema : Schema
    {
        public FilmeSchema(IServiceProvider provider) : base(provider)
        {
            Query = provider.GetRequiredService<FilmeQuery>();
            Mutation = provider.GetRequiredService<FilmeMutation>();
        }
    }
}
