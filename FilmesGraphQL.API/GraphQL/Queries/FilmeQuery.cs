using FilmesGraphQL.API.Data;
using FilmesGraphQL.API.GraphQL.Types;
using GraphQL;
using Microsoft.EntityFrameworkCore;

namespace FilmesGraphQL.API.GraphQL.Queries
{
    public class FilmeQuery : ObjectGraphType
    {
        public FilmeQuery()
        {
            Field<ListGraphType<FilmeType>>("filmes")
                .ResolveAsync(async ctx =>
                {
                    var filmesDbContext = ctx.RequestServices!.GetRequiredService<FilmesDbContext>();
                    return await filmesDbContext.Filmes
                        .AsNoTracking()
                        .ToListAsync();
                });

            Field<FilmeType>("filme")
                .Argument<NonNullGraphType<IdGraphType>>("id")
                .ResolveAsync(async contexto =>
                {
                    var filmesDbContext = contexto.RequestServices!.GetRequiredService<FilmesDbContext>();
                    var id = uint.Parse(contexto.GetArgument<string>("id"));
                    return await filmesDbContext.Filmes
                        .AsNoTracking()
                        .SingleOrDefaultAsync(f => f.Id == id);
                });
        }
    }
}
