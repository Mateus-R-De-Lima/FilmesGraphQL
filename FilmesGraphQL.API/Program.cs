using FilmesGraphQL.API.Data;
using FilmesGraphQL.API.GraphQL;
using FilmesGraphQL.API.GraphQL.DataLoaders;
using FilmesGraphQL.API.GraphQL.Mutations;
using FilmesGraphQL.API.GraphQL.Queries;
using FilmesGraphQL.API.GraphQL.Subscriptions;
using FilmesGraphQL.API.GraphQL.Subscriptions.Messages;
using FilmesGraphQL.API.GraphQL.Types;
using GraphQL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<FilmesDbContext>(options =>
    options.UseSqlServer(connectionString));

// Pub/sub compartilhado entre mutação e subscription
builder.Services.AddSingleton<FilmeMessage>();

// Schema e graph types precisam ser Singleton: a subscription WebSocket
// vive além do escopo HTTP e reutiliza o mesmo Schema.
builder.Services.AddSingleton<FilmeQuery>();
builder.Services.AddSingleton<FilmeMutation>();
builder.Services.AddSingleton<FilmeSubscription>();
builder.Services.AddSingleton<FilmeType>();

// Scoped: uma instância por request (resolvido via RequestServices nos resolvers)
builder.Services.AddScoped<AvaliacaoBatchData>();

builder.Services
    .AddGraphQL(b => b
        .AddSchema<FilmeSchema>(GraphQL.DI.ServiceLifetime.Singleton)
        .AddSystemTextJson()
        .AddDataLoader()
        .AddErrorInfoProvider(opt => opt.ExposeExceptionDetails = true)
        .AddGraphTypes(typeof(FilmeSchema).Assembly));

builder.Services.AddControllers();
builder.Services.AddOpenApi();



var app = builder.Build();
app.UseWebSockets();
app.UseGraphQL();
app.UseHttpsRedirection();


app.UseAuthorization();

app.MapControllers();

app.Run();
