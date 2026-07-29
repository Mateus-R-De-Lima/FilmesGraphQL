using FilmesGraphQL.API.Data;
using FilmesGraphQL.API.GraphQL.Types;
using FilmesGraphQL.API.GraphQL.Types.Inputs;
using GraphQL;
using Microsoft.EntityFrameworkCore;

namespace FilmesGraphQL.API.GraphQL.Mutations
{
    public class FilmeMutation : ObjectGraphType
    {
        public FilmeMutation(FilmesDbContext filmesDbContext)
        {
            Field<FilmePayloadType>("CreateFilme")
                .Arguments(
                    new QueryArgument<NonNullGraphType<FilmeInputType>>
                    {
                        Name = "filme",
                        Description = "Informações do filme a ser criado"
                    }).ResolveAsync(async ctx =>
                {
                    var filme = ctx.GetArgument<Filme>("filme");

                    var validationErrors = ValidateFilme(filme);
                    if (validationErrors.Count > 0)
                        return new FilmePayload { Errors = validationErrors };

                    filmesDbContext.Filmes.Add(filme);
                    await filmesDbContext.SaveChangesAsync();
                    return Ok(filme);
                });

            Field<FilmePayloadType>("UpdateFilme")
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
                    var id = ctx.GetArgument<uint>("id");
                    var input = ctx.GetArgument<Filme>("filme");

                    var validationErrors = ValidateFilme(input);
                    if (validationErrors.Count > 0)
                        return new FilmePayload { Errors = validationErrors };

                    var filme = await filmesDbContext.Filmes.FindAsync(id);
                    if (filme is null)
                        return Fail("Filme não encontrado", "NOT_FOUND", "id");

                    filme.Nome = input.Nome;
                    filme.Descricao = input.Descricao;
                    filme.DataDeLancamento = input.DataDeLancamento;
                    filme.Genero = input.Genero;

                    await filmesDbContext.SaveChangesAsync();
                    return Ok(filme);
                });

            Field<FilmePayloadType>("DeleteFilme").Arguments(
                new QueryArgument<NonNullGraphType<IdGraphType>>()
                {
                    Name = "id",
                    Description = "ID do filme a ser excluído"
                }
            ).ResolveAsync(async contexto =>
            {
                var id = contexto.GetArgument<uint>("id");
                var filme = await filmesDbContext.Filmes.FindAsync(id);

                if (filme is null)
                    return Fail("Filme não encontrado", "NOT_FOUND", "id");

                filmesDbContext.Remove(filme);
                await filmesDbContext.SaveChangesAsync();
                return Ok(filme);
            });
        }

        private static List<FilmeError> ValidateFilme(Filme filme)
        {
            var errors = new List<FilmeError>();

            if (string.IsNullOrWhiteSpace(filme.Nome))
            {
                errors.Add(new FilmeError
                {
                    Message = "O campo Nome é obrigatório",
                    Code = "VALIDATION",
                    Field = "filme.nome"
                });
            }

            if (string.IsNullOrWhiteSpace(filme.Descricao))
            {
                errors.Add(new FilmeError
                {
                    Message = "O campo Descrição é obrigatório",
                    Code = "VALIDATION",
                    Field = "filme.descricao"
                });
            }

            return errors;
        }

        private static FilmePayload Fail(string message, string code, string? field = null)
            => new()
            {
                Errors = [new FilmeError { Message = message, Code = code, Field = field }]
            };

        private static FilmePayload Ok(Filme filme)
            => new() { Filme = filme };
    }
}
