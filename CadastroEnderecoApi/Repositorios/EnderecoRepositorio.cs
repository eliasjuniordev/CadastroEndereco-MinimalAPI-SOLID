using CadastroEnderecoApi.Dominio;
using System.Collections.Concurrent;

namespace CadastroEnderecoApi.Repositorios
{
    public class EnderecoRepositorio : IEnderecoRepositorio
    {    
        private readonly ConcurrentDictionary<Guid, Endereco> _context = new();

        public Task SalvarAsync(Endereco endereco)
        {
            _context.TryAdd(endereco.Id, endereco);
            return Task.CompletedTask;
        }

        public Task<Endereco?> ObterPorIdAsync(Guid id)
        {
            _context.TryGetValue(id, out var endereco);
            return Task.FromResult(endereco);
        }
    }
}
