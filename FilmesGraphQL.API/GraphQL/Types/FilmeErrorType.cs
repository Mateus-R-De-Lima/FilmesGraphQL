namespace FilmesGraphQL.API.GraphQL.Types
{
    public class FilmeErrorType : ObjectGraphType<FilmeError>
    {
        public FilmeErrorType()
        {
            Field(x => x.Message).Description("Mensagem descritiva do erro");
            Field(x => x.Code).Description("Código estável do erro (ex: NOT_FOUND, VALIDATION)");
            Field(x => x.Field, nullable: true).Description("Campo relacionado ao erro, quando aplicável");
        }
    }
}
