using FilmesGraphQL.API.GraphQL.Types.Enums;

namespace FilmesGraphQL.API.GraphQL.Types
{
    public class FilmeType : ObjectGraphType<Filme>
    {
        public FilmeType()
        {
            // Mapeamento dos campos do modelo Filme para o tipo GraphQL
            Field(a => a.Id).Description("ID do filme");
            Field(a => a.Nome).Description("Nome do filme");
            Field(a => a.Descricao).Description("Descrição do filme");
            Field(a => a.DataDeLancamento).Description("Data de lançamento do filme");

            // Mapeamento do enum Genero para o tipo GraphQL GeneroType
            Field<GeneroType>("Genero").Description("Gênero do filme");

            // Mapeamento da lista de avaliações do filme
            Field<AvaliacaoType>("avaliacoes").Description("Avaliações do filme");


        }
    }
}
