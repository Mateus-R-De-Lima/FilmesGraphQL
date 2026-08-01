

using FilmeInfrastrutucture.Services;
using FilmesGraphQL.Domain.Models;
using FilmesGraphQL.Domain.Models.Enums;

var service = new FilmeService();

//var filme = await service.GetFilmeById(2);

//Console.WriteLine($"Filme : {filme.Nome}");

Console.WriteLine("__________________________________________________________");
//Console.WriteLine("Lista de Filmes");

//var listFilme = await service.GetAllFilmes();

//foreach (var filme in listFilme)
//{
//    Console.WriteLine($"Filme: {filme.Nome}");
//    Console.WriteLine($"Descrição: {filme.Descricao}");
//    Console.WriteLine($"Data de Lançamento: {filme.DataDeLancamento}");
//    Console.WriteLine($"Gênero: {filme.Genero}");
//    Console.WriteLine();
//}


//Console.WriteLine("Criar Filme");

//var filme = new Filme
//{
//    Nome = $"Filme Teste {new Random().Next(1, 100)}",
//    Descricao = "Descrição do Filme Teste",
//    DataDeLancamento = DateTime.UtcNow,
//    Genero = Genero.Acao
//};

//var filmeCriado = await service.CreateFilme(filme);

//Console.WriteLine("__________________________________________________________");

//Console.WriteLine("Buscando filme criado!");

//var buscarFilme = await service.GetFilmeById((int)filmeCriado.Id);

//Console.WriteLine($"Filme encontrado: {buscarFilme.Nome}");

//Console.WriteLine("__________________________________________________________");

//Console.WriteLine("Atualizando filme!");

//var filmeAtualizado = await service.UpdateFilme((int)filmeCriado.Id, new Filme
//{
//    Nome = $"Filme Teste Atualizado {new Random().Next(1, 100)}",
//    Descricao = "Descrição do Filme Teste Atualizado",
//    DataDeLancamento = DateTime.UtcNow,
//    Genero = Genero.Comedia
//});

//Console.WriteLine($"Filme atualizado: {filmeAtualizado.Nome}");

//Console.WriteLine("__________________________________________________________");

//Console.WriteLine("Deletando filme!");

//var deletado = await service.DeleteFilme((int)filmeCriado.Id);

//Console.WriteLine($"Filme deletado: {deletado}");

Console.WriteLine("Inciando Subscription");

var subscription = service.SubscriptionFilmeCriado();

subscription.Subscribe(filme =>
{
    Console.WriteLine($"Filme criado: {filme.Data.Filme.Id} - {filme.Data.Filme.Nome}");
});




Console.ReadKey();