using GraphQL.Client.Http;
using GraphQL.Client.Serializer.SystemTextJson;

namespace FilmeInfrastrutucture
{
    public class GraphQLClient
    {
        private string Endpoint  = "https://localhost:7136/graphql";

        protected readonly GraphQLHttpClient Client;

        public GraphQLClient()
        {
            Client = new GraphQLHttpClient(Endpoint,new SystemTextJsonSerializer());
        }
    }
}
