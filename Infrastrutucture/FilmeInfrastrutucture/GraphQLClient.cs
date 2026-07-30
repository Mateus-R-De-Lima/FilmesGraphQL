using GraphQL.Client.Http;
using GraphQL.Client.Serializer.SystemTextJson;

namespace FilmeInfrastrutucture
{
    public class GraphQLClient
    {
        private string Endpoint  = "https://localhost:7136/graphql";

        private readonly GraphQLHttpClient httpClient;

        public GraphQLClient()
        {
            httpClient = new GraphQLHttpClient(Endpoint,new SystemTextJsonSerializer());
        }
    }
}
