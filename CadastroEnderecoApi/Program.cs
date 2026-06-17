

using CadastroEnderecoApi.Endpoints;
using CadastroEnderecoApi.Repositorios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Injeção de Dependência (DIP do SOLID)
builder.Services.AddSingleton<IEnderecoRepositorio, EnderecoRepositorio>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Extensão que mapeia os endpoints isolados
app.MapEnderecoEndpoints();

app.Run();