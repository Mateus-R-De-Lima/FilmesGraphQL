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
            Field<ListGraphType<FilmeType>>("filmes")
                .ResolveAsync(async _ =>
                    await filmesDbContext.Filmes
                        .Include(f => f.Avaliacoes)
                        .ToListAsync());

            Field<FilmeType>("filme")
                .Argument<NonNullGraphType<IdGraphType>>("id")
                .ResolveAsync(async contexto =>
                {
                    var id = uint.Parse(contexto.GetArgument<string>("id"));
                    return await filmesDbContext.Filmes
                        .Include(f => f.Avaliacoes)
                        .SingleOrDefaultAsync(f => f.Id == id);
                });
        }
    }
}
