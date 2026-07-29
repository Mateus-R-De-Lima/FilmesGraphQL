using FilmesGraphQL.API.Data;
using FilmesGraphQL.API.GraphQL;
using FilmesGraphQL.API.GraphQL.DataLoaders;
using FilmesGraphQL.API.GraphQL.Mutations;
using FilmesGraphQL.API.GraphQL.Queries;
using FilmesGraphQL.API.GraphQL.Types;
using GraphQL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<FilmesDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<FilmeQuery>();
builder.Services.AddScoped<FilmeMutation>();
builder.Services.AddScoped<FilmeType>();
builder.Services.AddScoped<FilmeErrorType>();
builder.Services.AddScoped<FilmePayloadType>();
builder.Services.AddScoped<AvaliacaoBatchData>();

builder.Services
    .AddGraphQL(b => b
        .AddSchema<FilmeSchema>(GraphQL.DI.ServiceLifetime.Scoped)
        .AddSystemTextJson()
        .AddDataLoader()
        .AddGraphTypes(typeof(FilmeSchema).Assembly));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseGraphQL();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
