using System.Data;
using BancaWeb.Api.DTOs;
using BancaWeb.Api.Interfaces;
using BancaWeb.Api.Models;
using Dapper;

namespace BancaWeb.Api.Repositories;

/// <summary>
/// Repositorio de inversiones implementado exclusivamente con Dapper y Stored Procedures de SQL Server.
/// </summary>
public sealed class InversionRepository(IDbConnectionFactory connectionFactory) : IInversionRepository
{
    public async Task<IEnumerable<Instrumento>> ObtenerInstrumentosAsync(string? tipoInstrumento = null, string? mercado = null)
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@TipoInstrumento", tipoInstrumento, DbType.String);
        parameters.Add("@Mercado", mercado, DbType.String);

        return await connection.QueryAsync<Instrumento>(
            "dbo.sp_ObtenerInstrumentos",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<PortafolioItemDto>> ObtenerPortafolioAsync(string? tipoInstrumento = null, string? mercado = null)
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@TipoInstrumento", tipoInstrumento, DbType.String);
        parameters.Add("@Mercado", mercado, DbType.String);

        return await connection.QueryAsync<PortafolioItemDto>(
            "dbo.sp_ObtenerPortafolio",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<RegistrarInversionResponse> RegistrarInversionAsync(RegistrarInversionRequest request)
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@InstrumentoId", request.InstrumentoId, DbType.Int32);
        parameters.Add("@FechaCompra", request.FechaCompra.Date, DbType.Date);
        parameters.Add("@Cantidad", request.Cantidad, DbType.Decimal);
        parameters.Add("@PrecioCompra", request.PrecioCompra, DbType.Decimal);
        parameters.Add("@MonedaCompra", request.MonedaCompra, DbType.String);
        parameters.Add("@TasaPactada", request.TasaPactada, DbType.Decimal);
        parameters.Add("@PlazoDias", request.PlazoDias, DbType.Int32);
        parameters.Add("@Notas", request.Notas, DbType.String);

        return await connection.QuerySingleAsync<RegistrarInversionResponse>(
            "dbo.sp_RegistrarInversion",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> EliminarInversionAsync(int portafolioId)
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@PortafolioId", portafolioId, DbType.Int32);

        var result = await connection.QuerySingleOrDefaultAsync<dynamic>(
            "dbo.sp_EliminarInversion",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result is not null && (bool)result.Eliminado;
    }

    public async Task<HistoricoPrecio> GuardarHistoricoPrecioAsync(GuardarHistoricoPrecioRequest request)
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@InstrumentoId", request.InstrumentoId, DbType.Int32);
        parameters.Add("@Simbolo", request.Simbolo, DbType.String);
        parameters.Add("@Fecha", request.Fecha.Date, DbType.Date);
        parameters.Add("@PrecioApertura", request.PrecioApertura > 0 ? request.PrecioApertura : request.PrecioCierre, DbType.Decimal);
        parameters.Add("@PrecioMaximo", request.PrecioMaximo > 0 ? request.PrecioMaximo : request.PrecioCierre, DbType.Decimal);
        parameters.Add("@PrecioMinimo", request.PrecioMinimo > 0 ? request.PrecioMinimo : request.PrecioCierre, DbType.Decimal);
        parameters.Add("@PrecioCierre", request.PrecioCierre, DbType.Decimal);
        parameters.Add("@Volumen", request.Volumen, DbType.Int64);
        parameters.Add("@Fuente", request.Fuente, DbType.String);

        return await connection.QuerySingleAsync<HistoricoPrecio>(
            "dbo.sp_GuardarHistoricoPrecio",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<HistoricoPrecio>> ObtenerHistoricoPreciosAsync(int? instrumentoId, string? simbolo, int dias = 120)
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@InstrumentoId", instrumentoId, DbType.Int32);
        parameters.Add("@Simbolo", simbolo, DbType.String);
        parameters.Add("@Dias", dias, DbType.Int32);

        return await connection.QueryAsync<HistoricoPrecio>(
            "dbo.sp_ObtenerHistoricoPrecios",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<AnalisisComparativoDbRow>> ObtenerAnalisisComparativoAsync(string? tipoInstrumento = null)
    {
        using var connection = connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@TipoInstrumento", tipoInstrumento, DbType.String);

        return await connection.QueryAsync<AnalisisComparativoDbRow>(
            "dbo.sp_ObtenerAnalisisComparativo",
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
