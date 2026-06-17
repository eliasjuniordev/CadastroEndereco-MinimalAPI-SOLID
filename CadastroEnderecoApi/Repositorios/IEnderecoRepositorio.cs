using CadastroEnderecoApi.Dominio;

namespace CadastroEnderecoApi.Repositorios

{ 
    public interface IEnderecoRepositorio
    {
        Task SalvarAsync(Endereco endereco);
        Task<Endereco?> ObterPorIdAsync(Guid id);
    }
}
