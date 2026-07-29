using FilmesGraphQL.API.GraphQL.Types.Enums;

namespace FilmesGraphQL.API.GraphQL.Types.Inputs
{
    public class FilmeInputType : InputObjectGraphType<Filme>
    {
        public FilmeInputType()
        {
            // No exemplo abaixo, o campo "Nome" é definido como um campo de entrada do tipo StringGraphType, com uma descrição associada.
            // É uma opção, caso não quera usar a propriedade diretamente do modelo Filme. No entanto, neste caso, estamos usando a propriedade diretamente.
            //Field<StringGraphType>("Nome").Description("Título do filme");


            Field(x => x.Nome).Description("Título do filme");
            Field(x => x.Descricao).Description("Descrição do filme");
            Field(x => x.DataDeLancamento).Description("Ano de lançamento do filme");
            Field(a => a.Genero, type: typeof(GeneroType))
                .Description("Gênero do filme");

        }
    }
}
