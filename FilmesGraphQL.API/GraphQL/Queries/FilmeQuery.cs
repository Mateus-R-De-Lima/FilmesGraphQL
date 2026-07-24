using FilmesGraphQL.API.Data;
using FilmesGraphQL.API.GraphQL.Types;
using GraphQL;
using Microsoft.EntityFrameworkCore;

namespace FilmesGraphQL.API.GraphQL.Queries
{
    public class FilmeQuery : ObjectGraphType
    {
        public FilmeQuery(FilmesDbContext filmesDbContext)
        {
            Field<ListGraphType<FilmeType>>("filmes").ResolveAsync(async a => await filmesDbContext.Filmes.ToListAsync());

            Field<FilmeType>("filme")
                .Arguments(
                new QueryArguments(new QueryArgument<NonNullGraphType<UIntGraphType>>()
                {
                    Name = "id",
                })).ResolveAsync(async contexto =>
                {
                    var id = contexto.GetArgument<uint>("id");
                    return await filmesDbContext.Filmes.SingleAsync(a => a.Id == id);

                });



        }
    }
}
