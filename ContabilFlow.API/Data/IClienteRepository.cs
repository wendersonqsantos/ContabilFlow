namespace ContabilFlow.API.Repositories;

public interface IClienteRepository
{
    // Método para verificar se já existe um cliente com o mesmo documento
    Task<bool> ExisteDocumentoAsync(string documento);
}