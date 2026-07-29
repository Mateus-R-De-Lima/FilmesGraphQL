using FilmesGraphQL.API.GraphQL.Types.Enums;

namespace FilmesGraphQL.API.GraphQL.Types.Inputs
{
    public class FilmeInputType : InputObjectGraphType<Filme>
    {
        public FilmeInputType()
        {
            Field(x => x.Nome, type: typeof(NonNullGraphType<StringGraphType>))
                .Description("Título do filme");
            Field(x => x.Descricao, type: typeof(NonNullGraphType<StringGraphType>))
                .Description("Descrição do filme");
            Field(x => x.DataDeLancamento, type: typeof(NonNullGraphType<DateTimeGraphType>))
                .Description("Ano de lançamento do filme");
            Field(a => a.Genero, type: typeof(NonNullGraphType<GeneroType>))
                .Description("Gênero do filme");
        }
    }
}
