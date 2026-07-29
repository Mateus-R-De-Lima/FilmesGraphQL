using FilmesGraphQL.API.GraphQL.Types;
using FilmesGraphQL.API.GraphQL.Types.Inputs;

namespace FilmesGraphQL.API.GraphQL.Mutations
{
    public class FilmeMutation : ObjectGraphType
    {
        public FilmeMutation()
        {
            Field<FilmeType>("CreateFilme")
                .Arguments( // Arguments são os parâmetros que a mutação recebe. No caso, estamos recebendo um objeto do tipo FilmeInputType, que contém as informações necessárias para criar um novo filme.
                new QueryArgument<NonNullGraphType<FilmeInputType>>
                {
                    Name = "filme",
                    Description = "Informações do filme a ser criado"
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
                );

            Field<BooleanGraphType>("DeleteFilme").Arguments(
                new QueryArgument<NonNullGraphType<IdGraphType>>()
                {
                    Name = "id",
                    Description = "ID do filme a ser excluído"
                }
            );
        }
    }
}
