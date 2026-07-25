using FilmesGraphQL.API.Data;
using Microsoft.EntityFrameworkCore;

namespace FilmesGraphQL.API.GraphQL.DataLoaders
{
    public class AvaliacaoBatchData(FilmesDbContext db)
    {
        public async Task<ILookup<uint, Avaliacao>> GetByFilmeIdsAsync(
            IEnumerable<uint> filmeIds,
            CancellationToken ct)
        {
            var ids = filmeIds.ToList();
            var avaliacoes = await db.Avaliacoes
                .AsNoTracking()
                .Where(a => ids.Contains(a.FilmeId))
                .ToListAsync(ct);

            return avaliacoes.ToLookup(a => a.FilmeId);
        }
    }
}
