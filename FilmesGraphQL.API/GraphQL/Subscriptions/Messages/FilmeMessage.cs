using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace FilmesGraphQL.API.GraphQL.Subscriptions.Messages
{
    public class FilmeMessage
    {
        private readonly ISubject<Filme> _filmeMessage = new ReplaySubject<Filme>(1);

        public Filme CreateFilme(Filme filme)
        {
            _filmeMessage.OnNext(filme);
            return filme;
        }

        public IObservable<Filme> ReceberFilme()
        {
            return _filmeMessage.AsObservable();
        }
    }
}
