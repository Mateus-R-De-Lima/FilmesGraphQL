

using FilmeInfrastrutucture.Services;

var service = new FilmeService();

var filme = await service.GetFilmeById(2);

Console.WriteLine($"Filme : {filme.Nome}");

Console.ReadKey();