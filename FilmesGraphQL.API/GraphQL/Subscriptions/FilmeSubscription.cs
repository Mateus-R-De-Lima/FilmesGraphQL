using FilmesGraphQL.API.GraphQL.Subscriptions.Messages;
using FilmesGraphQL.API.GraphQL.Types;

namespace FilmesGraphQL.API.GraphQL.Subscriptions
{
    public class FilmeSubscription : ObjectGraphType
    {
        private readonly FilmeMessage _filmeMessage;
        public FilmeSubscription(FilmeMessage filmeMessage)
        {
            _filmeMessage = filmeMessage;
            Field<FilmeType, Filme>("filmeCriado").ResolveStream(ctx =>
            {
                return _filmeMessage.ReceberFilme();
            });
        }
    }
}
