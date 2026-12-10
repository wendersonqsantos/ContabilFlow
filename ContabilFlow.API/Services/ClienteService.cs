using ContabilFlow.API.Models;
using ContabilFlow.API.Repositories;
using System.Linq;
namespace ContabilFlow.API.Services;

public class ClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<Cliente> CadastrarAsync(
    string nome,
    string documento,
    DateTime dataNascimento,
    string email,
    string telefone,
    Endereco endereco)
    {
        if (string.IsNullOrWhiteSpace(documento))
        {
            throw new ArgumentException("O documento é obrigatório.");
        }

        string documentoNumerico = new string(
            documento.Where(char.IsDigit).ToArray()
        );

        if (await _repository.ExisteDocumentoAsync(documentoNumerico))
        {
            throw new InvalidOperationException(
                "Já existe um cliente cadastrado com este CPF ou CNPJ."
            );
        }

        Cliente cliente = new Cliente(
            nome,
            documentoNumerico,
            dataNascimento,
            email,
            telefone,
            endereco
        );

        return cliente;
    }
}