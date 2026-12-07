using System.Data;
using BancaWeb.Api.Interfaces;
using Microsoft.Data.SqlClient;

namespace BancaWeb.Api.Repositories;

/// <summary>
/// Crea instancias de SqlConnection (IDbConnection) usando la cadena BancaWebDb configurada en appsettings.
/// </summary>
public sealed class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private readonly string _connectionString = configuration.GetConnectionString("BancaWebDb")
        ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'BancaWebDb' en la configuración.");

    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}
