using FilmesGraphQL.API.GraphQL.DataLoaders;
using FilmesGraphQL.API.GraphQL.Types.Enums;
using GraphQL;
using GraphQL.DataLoader;

namespace FilmesGraphQL.API.GraphQL.Types
{
    public class FilmeType : ObjectGraphType<Filme>
    {
        public FilmeType(IDataLoaderContextAccessor accessor)
        {
            Field(a => a.Id).Description("ID do filme");
            Field(a => a.Nome).Description("Nome do filme");
            Field(a => a.Descricao).Description("Descrição do filme");
            Field(a => a.DataDeLancamento).Description("Data de lançamento do filme");

            Field(a => a.Genero, type: typeof(GeneroType))
                .Description("Gênero do filme");

            Field<ListGraphType<AvaliacaoType>, IEnumerable<Avaliacao>>("avaliacoes")
                .Description("Avaliações do filme")
                .ResolveAsync(ctx =>
                {
                    var avaliacoes = ctx.RequestServices!.GetRequiredService<AvaliacaoBatchData>();
                    var loader = accessor.Context!
                        .GetOrAddCollectionBatchLoader<uint, Avaliacao>(
                            "AvaliacoesByFilmeId",
                            avaliacoes.GetByFilmeIdsAsync);

                    return loader.LoadAsync(ctx.Source.Id);
                });
        }
    }
}
