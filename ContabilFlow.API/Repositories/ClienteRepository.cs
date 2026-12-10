using ContabilFlow.API.Models;

namespace ContabilFlow.API.Repositories;

public class ClienteRepository : IClienteRepository
{
    public async Task<bool> ExisteDocumentoAsync(string documento)
    {
        // Futuramente faremos a consulta no SQL Server.

        await Task.CompletedTask;

        return false;
    }
    
}
