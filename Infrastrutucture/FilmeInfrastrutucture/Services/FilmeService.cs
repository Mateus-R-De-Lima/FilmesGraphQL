using FilmeInfrastrutucture.DTO;
using FilmesGraphQL.Domain.Models;
using GraphQL;

namespace FilmeInfrastrutucture.Services
{
    public class FilmeService : GraphQLClient
    {
        public async Task<Filme> GetFilmeById(int id)
        {
            var query = new GraphQLRequest()
            {
                Query = @"
                query GetFilmeById($id: ID!) {
                    filme(id: $id) {
                        id
                        nome
                        descricao
                        dataDeLancamento
                        genero 
                    }
                }",
                Variables = new { id=1 }
            };

            var resposta = await Client.SendQueryAsync<ResponseFilmeDTO>(query);

            return resposta.Data.Filme;
        }

        public async Task<List<Filme>> GetAllFilmes()
        {
            var query = new GraphQLRequest()
            {
                Query = @"{         
                    filmes {
                        id
                        nome
                        descricao
                        dataDeLancamento
                        genero 
                    }}"
            };
            var resposta = await Client.SendQueryAsync<ResponseListFilmesDTO>(query);
            return resposta.Data.Filmes;
        }
    }
}
