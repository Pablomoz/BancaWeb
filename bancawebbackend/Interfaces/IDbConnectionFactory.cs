using System.Data;

namespace BancaWeb.Api.Interfaces;

/// <summary>
/// Fábrica de conexiones IDbConnection para ejecución de Stored Procedures vía Dapper.
/// </summary>
public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
