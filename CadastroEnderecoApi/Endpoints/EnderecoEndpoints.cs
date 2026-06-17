
using CadastroEnderecoApi.Dominio;
using CadastroEnderecoApi.Repositorios;

namespace CadastroEnderecoApi.Endpoints
{
    public static class EnderecoEndpoints
    {
        public record CreateEnderecoRequest(string Cep, string Logradouro, string Numero, string Bairro, string Cidade, string Estado);

        public static void MapEnderecoEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/enderecos").WithTags("Enderecos");       
            group.MapPost("/", async (CreateEnderecoRequest request, IEnderecoRepositorio repository) =>
            {
                var endereco = new Endereco(request.Cep, request.Logradouro, request.Numero, request.Bairro, request.Cidade, request.Estado);

                var (isValid, errors) = endereco.Validate();
                if (!isValid) return Results.BadRequest(new { message = "Falha na validação do endereço", errors });

                await repository.SalvarAsync(endereco);
                return Results.Created($"/api/enderecos/{endereco.Id}", endereco);
            });

            group.MapGet("/{id:guid}", async (Guid id, IEnderecoRepositorio repository) =>
            {
                var endereco = await repository.ObterPorIdAsync(id);
                return endereco is null ? Results.NotFound(new { message = "Endereço não encontrado." }) : Results.Ok(endereco);
            });
        }
    }
}
