

using FilmeInfrastrutucture.Services;

var service = new FilmeService();

//var filme = await service.GetFilmeById(2);

//Console.WriteLine($"Filme : {filme.Nome}");

Console.WriteLine("__________________________________________________________");
Console.WriteLine("Lista de Filmes");

var listFilme = await service.GetAllFilmes();

foreach (var filme in listFilme)
{
    Console.WriteLine($"Filme: {filme.Nome}");
    Console.WriteLine($"Descrição: {filme.Descricao}");
    Console.WriteLine($"Data de Lançamento: {filme.DataDeLancamento}");
    Console.WriteLine($"Gênero: {filme.Genero}");
    Console.WriteLine();
}


Console.ReadKey();