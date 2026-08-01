using FilmesGraphQL.API.Data;
using FilmesGraphQL.API.GraphQL.Subscriptions.Messages;
using FilmesGraphQL.API.GraphQL.Types;
using FilmesGraphQL.API.GraphQL.Types.Inputs;
using GraphQL;
using Microsoft.EntityFrameworkCore;

namespace FilmesGraphQL.API.GraphQL.Mutations
{
    public class FilmeMutation : ObjectGraphType
    {
        public FilmeMutation(FilmeMessage filmeMessage)
        {
            Field<FilmeType>("CreateFilme")
                .Arguments( // Arguments são os parâmetros que a mutação recebe. No caso, estamos recebendo um objeto do tipo FilmeInputType, que contém as informações necessárias para criar um novo filme.
                new QueryArgument<NonNullGraphType<FilmeInputType>>
                {
                    Name = "filme",
                    Description = "Informações do filme a ser criado"
                }).ResolveAsync(async ctx =>
                {
                    var filmesDbContext = ctx.RequestServices!.GetRequiredService<FilmesDbContext>();
                    var filme = ctx.GetArgument<Filme>("filme");
                    Console.WriteLine(filme.Nome);
                    filmesDbContext.Filmes.Add(filme);
                    await filmesDbContext.SaveChangesAsync();

                    // Notifica os assinantes da mutação de criação de filme
                    filmeMessage.CreateFilme(filme);

                    return filme;
                });


            Field<FilmeType>("UpdateFilme")
                .Arguments(
                    new QueryArgument<NonNullGraphType<IdGraphType>>()
                    {
                        Name = "id",
                        Description = "ID do filme a ser atualizado"
                    },
                    new QueryArgument<NonNullGraphType<FilmeInputType>>()
                    {
                        Name = "filme",
                        Description = "Informações do filme a ser atualizado"
                    }
                ).ResolveAsync(async ctx =>
                {
                    var filmesDbContext = ctx.RequestServices!.GetRequiredService<FilmesDbContext>();
                    var id = ctx.GetArgument<uint>("id");
                    var filme = ctx.GetArgument<Filme>("filme");                   

                    filme.Id = id;
                  
                    filmesDbContext.Filmes.Update(filme);
                    await filmesDbContext.SaveChangesAsync();
                    return filme;
                });

            Field<BooleanGraphType>("DeleteFilme").Arguments(
                new QueryArgument<NonNullGraphType<IdGraphType>>()
                {
                    Name = "id",
                    Description = "ID do filme a ser excluído"
                }
            ).ResolveAsync( async contexto =>
            {
                var filmesDbContext = contexto.RequestServices!.GetRequiredService<FilmesDbContext>();
                var id = contexto.GetArgument<uint>("id");
                var filme = await filmesDbContext.Filmes.FindAsync(id);

                if (filme is not null)
                {
                    filmesDbContext.Remove(filme);
                    await filmesDbContext.SaveChangesAsync();
                    return true;
                }
                ;

                return false;

            });
        }
    }
}
