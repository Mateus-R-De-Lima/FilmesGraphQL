using FilmesGraphQL.API.GraphQL.Types.Enums;

namespace FilmesGraphQL.API.GraphQL.Types
{
    public class FilmeType : ObjectGraphType<Filme>
    {
        public FilmeType()
        {
            Field(a => a.Id).Description("ID do filme");
            Field(a => a.Nome).Description("Nome do filme");
            Field(a => a.Descricao).Description("Descrição do filme");
            Field(a => a.DataDeLancamento).Description("Data de lançamento do filme");

            Field(a => a.Genero, type: typeof(GeneroType))
                .Description("Gênero do filme");

            Field(a => a.Avaliacoes, nullable: true, type: typeof(ListGraphType<AvaliacaoType>))
                .Description("Avaliações do filme");
        }
    }
}
