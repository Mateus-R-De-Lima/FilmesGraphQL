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
                Variables = new { id = id }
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

        public async Task<Filme> CreateFilme(Filme filme)
        {
            var mutation = new GraphQLRequest()
            {
                Query = @"
                mutation CreateFilme($filme: FilmeInput!) {
                    filme:
                    createFilme(filme: $filme) {    
                        id
                        nome
                        descricao
                        dataDeLancamento
                        genero 
                    }
                }",
                Variables = new { filme = new { filme.Nome, filme.Descricao, filme.DataDeLancamento, filme.Genero } }
            };
            var resposta = await Client.SendMutationAsync<ResponseFilmeDTO>(mutation);
            return resposta.Data.Filme;
        }


        public async Task<Filme> UpdateFilme(int id, Filme filme)
        {
            var mutation = new GraphQLRequest()
            {
                Query = @"
                    mutation UpdateFilme($id: ID!, $filme: FilmeInput!) {
                     filme:   updateFilme(id: $id, filme: $filme) {
                            id
                            nome
                            descricao
                            dataDeLancamento
                            genero 
                        }
                    }",
                Variables = new { id, filme = new { filme.Nome, filme.Descricao, filme.DataDeLancamento, filme.Genero } }
            };
            var resposta = await Client.SendMutationAsync<ResponseFilmeDTO>(mutation);
            return resposta.Data.Filme;
        }

        public async Task<bool> DeleteFilme(int id)
        {
            var mutation = new GraphQLRequest()
            {
                Query = @"
                    mutation DeleteFilme($id: ID!) {
                      deletado:  deleteFilme(id: $id)
                    }",
                Variables = new { id }
            };
            var resposta = await Client.SendMutationAsync<ResponseDeleteFilme>(mutation);
            return resposta.Data.Deletado;
        }


        public IObservable<GraphQLResponse<ResponseFilmeDTO>> SubscriptionFilmeCriado()
        {
            var query = new GraphQLRequest()
            {
                Query = @"
                   subscription FilmeCriado {
                  filme :  filmeCriado {
                                     id
                                     nome
                                     descricao
                                     dataDeLancamento
                                     genero
                                 }
                }"
            };

            return Client.CreateSubscriptionStream<ResponseFilmeDTO>(query);
             
        }

    }
}
