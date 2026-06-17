namespace CadastroEnderecoApi.Dominio
{
 
    public class Endereco
    {
        public Guid Id { get; private set; }
        public string Cep { get; private set; }
        public string Rua { get; private set; }
        public string Numero { get; private set; }
        public string Bairro { get; private set; }
        public string Cidade { get; private set; }
        public string Estado { get; private set; }

        public Endereco(string cep, string rua, string numero, string bairro, string cidade, string estado)
        {
            Id = Guid.NewGuid();
            Cep = cep;
            Rua = rua;
            Numero = numero;
            Bairro = bairro;
            Cidade = cidade;
            Estado = estado;
        }

        public (bool IsValid, string[] Errors) Validate()
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(Cep) || Cep.Length != 8) errors.Add("CEP inválido. Deve conter 8 dígitos.");
            if (string.IsNullOrWhiteSpace(Rua)) errors.Add("A rua é obrigatória.");
            if (string.IsNullOrWhiteSpace(Numero)) errors.Add("O número é obrigatório.");

            return (errors.Count == 0, errors.ToArray());
        }
    }
}
