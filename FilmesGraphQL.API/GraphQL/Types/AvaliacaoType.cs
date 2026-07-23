namespace FilmesGraphQL.API.GraphQL.Types
{
    public class AvaliacaoType : ObjectGraphType<Avaliacao>
    {
        public AvaliacaoType()
        {
            Field(a => a.Id).Description("ID da avaliação");
            Field(a => a.Nota).Description("Nota da avaliação");
            Field(a => a.Comentario).Description("Comentário da avaliação");
            Field(a => a.DataDoComentario).Description("Data do comentário da avaliação");
            Field(a => a.FilmeId).Description("ID do filme associado à avaliação");
        }
    }
}