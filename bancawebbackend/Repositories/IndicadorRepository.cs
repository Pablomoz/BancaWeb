using System.Data;
using BancaWeb.Api.Interfaces;
using BancaWeb.Api.Models;
using Dapper;

namespace BancaWeb.Api.Repositories;

/// <summary>
/// Repositorio de indicadores económicos (UF, TPM, Dólar, IPC) vía Dapper + Stored Procedures.
/// </summary>
public sealed class IndicadorRepository(IDbConnectionFactory connectionFactory) : IIndicadorRepository
{
    public async Task<IEnumerable<IndicadorEconomico>> ObtenerIndicadoresRecientesAsync()
    {
        using var connection = connectionFactory.CreateConnection();
        return await connection.QueryAsync<IndicadorEconomico>(
            "dbo.sp_ObtenerIndicadoresRecientes",
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IndicadorEconomico> GuardarIndicadorEconomicoAsync(
        string codigo,
        string nombre,
        string unidadMedida,
        DateTime fecha,
        decimal valor,
        decimal? variacionDiaria = null,
        string fuente = "mindicador.cl")
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Codigo", codigo, DbType.String);
        parameters.Add("@Nombre", nombre, DbType.String);
        parameters.Add("@UnidadMedida", unidadMedida, DbType.String);
        parameters.Add("@Fecha", fecha.Date, DbType.Date);
        parameters.Add("@Valor", valor, DbType.Decimal);
        parameters.Add("@VariacionDiaria", variacionDiaria, DbType.Decimal);
        parameters.Add("@Fuente", fuente, DbType.String);

        return await connection.QuerySingleAsync<IndicadorEconomico>(
            "dbo.sp_GuardarIndicadorEconomico",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
