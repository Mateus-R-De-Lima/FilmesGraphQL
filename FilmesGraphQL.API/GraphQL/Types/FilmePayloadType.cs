namespace FilmesGraphQL.API.GraphQL.Types
{
    public class FilmePayloadType : ObjectGraphType<FilmePayload>
    {
        public FilmePayloadType()
        {
            Field(x => x.Filme, type: typeof(FilmeType))
                .Description("Filme resultante da operação, quando bem-sucedida");
            Field(x => x.Errors, type: typeof(NonNullGraphType<ListGraphType<NonNullGraphType<FilmeErrorType>>>))
                .Description("Erros de negócio retornados pela mutation");
            Field(x => x.Success)
                .Description("Indica se a operação foi concluída sem erros");
        }
    }
}
