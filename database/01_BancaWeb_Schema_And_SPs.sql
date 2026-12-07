/* ============================================================================
   BancaWeb - Script de Creación de Base de Datos, Tablas y Stored Procedures
   Motor: Microsoft SQL Server Express
   Acceso a Datos: Exclusivamente Dapper + Stored Procedures (Sin EF)
   ============================================================================ */

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'BancaWeb')
BEGIN
    CREATE DATABASE BancaWeb;
END
GO

USE BancaWeb;
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   1. TABLAS NORMALIZADAS
   ============================================================================ */

IF OBJECT_ID(N'dbo.Instrumentos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Instrumentos
    (
        InstrumentoId     INT IDENTITY(1,1) NOT NULL,
        Simbolo           NVARCHAR(30)      NOT NULL,
        Nombre            NVARCHAR(150)     NOT NULL,
        TipoInstrumento   NVARCHAR(30)      NOT NULL,
        Mercado           NVARCHAR(10)      NOT NULL,
        Moneda            NVARCHAR(10)      NOT NULL,
        Administradora    NVARCHAR(120)     NULL,
        Serie             NVARCHAR(30)      NULL,
        TacAnual          DECIMAL(8,4)      NULL,
        TasaNominalAnual  DECIMAL(8,4)      NULL,
        PlazoDias         INT               NULL,
        Sector            NVARCHAR(80)      NULL,
        Activo            BIT               NOT NULL CONSTRAINT DF_Instrumentos_Activo DEFAULT (1),
        FechaCreacion     DATETIME2(0)      NOT NULL CONSTRAINT DF_Instrumentos_FechaCreacion DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_Instrumentos PRIMARY KEY CLUSTERED (InstrumentoId ASC),
        CONSTRAINT UQ_Instrumentos_Simbolo UNIQUE (Simbolo),
        CONSTRAINT CK_Instrumentos_Tipo CHECK (TipoInstrumento IN (N'ACCION', N'FONDO_MUTUO', N'DEPOSITO_PLAZO', N'CUENTA_AHORRO')),
        CONSTRAINT CK_Instrumentos_Mercado CHECK (Mercado IN (N'CL', N'US')),
        CONSTRAINT CK_Instrumentos_Moneda CHECK (Moneda IN (N'CLP', N'USD', N'UF'))
    );
END
ELSE
BEGIN
    IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Instrumentos_Tipo' AND parent_object_id = OBJECT_ID(N'dbo.Instrumentos'))
        ALTER TABLE dbo.Instrumentos DROP CONSTRAINT CK_Instrumentos_Tipo;

    ALTER TABLE dbo.Instrumentos
        ADD CONSTRAINT CK_Instrumentos_Tipo CHECK (TipoInstrumento IN (N'ACCION', N'FONDO_MUTUO', N'DEPOSITO_PLAZO', N'CUENTA_AHORRO'));
END
GO

IF OBJECT_ID(N'dbo.Portafolio', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Portafolio
    (
        PortafolioId      INT IDENTITY(1,1) NOT NULL,
        InstrumentoId     INT               NOT NULL,
        FechaCompra       DATE              NOT NULL,
        Cantidad          DECIMAL(18,6)     NOT NULL,
        PrecioCompra      DECIMAL(18,6)     NOT NULL,
        MonedaCompra      NVARCHAR(10)      NOT NULL CONSTRAINT DF_Portafolio_MonedaCompra DEFAULT (N'CLP'),
        MontoInvertido    DECIMAL(18,2)     NOT NULL,
        TasaPactada       DECIMAL(8,4)      NULL,
        PlazoDias         INT               NULL,
        FechaVencimiento  DATE              NULL,
        Notas             NVARCHAR(300)     NULL,
        Activo            BIT               NOT NULL CONSTRAINT DF_Portafolio_Activo DEFAULT (1),
        FechaRegistro     DATETIME2(0)      NOT NULL CONSTRAINT DF_Portafolio_FechaRegistro DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_Portafolio PRIMARY KEY CLUSTERED (PortafolioId ASC),
        CONSTRAINT FK_Portafolio_Instrumentos FOREIGN KEY (InstrumentoId) REFERENCES dbo.Instrumentos(InstrumentoId),
        CONSTRAINT CK_Portafolio_Cantidad CHECK (Cantidad > 0),
        CONSTRAINT CK_Portafolio_PrecioCompra CHECK (PrecioCompra > 0),
        CONSTRAINT CK_Portafolio_MontoInvertido CHECK (MontoInvertido > 0),
        CONSTRAINT CK_Portafolio_MonedaCompra CHECK (MonedaCompra IN (N'CLP', N'USD', N'UF'))
    );
END
GO

IF OBJECT_ID(N'dbo.HistoricoPrecios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HistoricoPrecios
    (
        HistoricoId       BIGINT IDENTITY(1,1) NOT NULL,
        InstrumentoId     INT                  NOT NULL,
        Fecha             DATE                 NOT NULL,
        PrecioApertura    DECIMAL(18,6)        NOT NULL,
        PrecioMaximo      DECIMAL(18,6)        NOT NULL,
        PrecioMinimo      DECIMAL(18,6)        NOT NULL,
        PrecioCierre      DECIMAL(18,6)        NOT NULL,
        Volumen           BIGINT               NOT NULL CONSTRAINT DF_HistoricoPrecios_Volumen DEFAULT (0),
        Fuente            NVARCHAR(60)         NOT NULL CONSTRAINT DF_HistoricoPrecios_Fuente DEFAULT (N'SISTEMA'),
        FechaRegistro     DATETIME2(0)         NOT NULL CONSTRAINT DF_HistoricoPrecios_FechaRegistro DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_HistoricoPrecios PRIMARY KEY CLUSTERED (HistoricoId ASC),
        CONSTRAINT FK_HistoricoPrecios_Instrumentos FOREIGN KEY (InstrumentoId) REFERENCES dbo.Instrumentos(InstrumentoId),
        CONSTRAINT UQ_HistoricoPrecios_Instrumento_Fecha UNIQUE (InstrumentoId, Fecha),
        CONSTRAINT CK_HistoricoPrecios_PrecioCierre CHECK (PrecioCierre > 0)
    );
END
GO

IF OBJECT_ID(N'dbo.IndicadoresEconomicos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IndicadoresEconomicos
    (
        IndicadorId       INT IDENTITY(1,1) NOT NULL,
        Codigo            NVARCHAR(20)      NOT NULL,
        Nombre            NVARCHAR(100)     NOT NULL,
        UnidadMedida      NVARCHAR(30)      NOT NULL,
        Fecha             DATE              NOT NULL,
        Valor             DECIMAL(18,4)     NOT NULL,
        VariacionDiaria   DECIMAL(10,4)     NULL,
        Fuente            NVARCHAR(60)      NOT NULL CONSTRAINT DF_IndicadoresEconomicos_Fuente DEFAULT (N'mindicador.cl'),
        FechaRegistro     DATETIME2(0)      NOT NULL CONSTRAINT DF_IndicadoresEconomicos_FechaRegistro DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_IndicadoresEconomicos PRIMARY KEY CLUSTERED (IndicadorId ASC),
        CONSTRAINT UQ_IndicadoresEconomicos_Codigo_Fecha UNIQUE (Codigo, Fecha),
        CONSTRAINT CK_IndicadoresEconomicos_Codigo CHECK (Codigo IN (N'UF', N'TPM', N'DOLAR', N'IPC'))
    );
END
GO

/* ============================================================================
   2. ÍNDICES DE RENDIMIENTO
   ============================================================================ */

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Portafolio_Instrumento_Activo' AND object_id = OBJECT_ID(N'dbo.Portafolio'))
    CREATE NONCLUSTERED INDEX IX_Portafolio_Instrumento_Activo ON dbo.Portafolio (InstrumentoId, Activo);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HistoricoPrecios_Instrumento_Fecha' AND object_id = OBJECT_ID(N'dbo.HistoricoPrecios'))
    CREATE NONCLUSTERED INDEX IX_HistoricoPrecios_Instrumento_Fecha ON dbo.HistoricoPrecios (InstrumentoId, Fecha DESC) INCLUDE (PrecioCierre, PrecioApertura, PrecioMaximo, PrecioMinimo, Volumen);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_IndicadoresEconomicos_Codigo_Fecha' AND object_id = OBJECT_ID(N'dbo.IndicadoresEconomicos'))
    CREATE NONCLUSTERED INDEX IX_IndicadoresEconomicos_Codigo_Fecha ON dbo.IndicadoresEconomicos (Codigo, Fecha DESC) INCLUDE (Valor, VariacionDiaria);
GO

/* ============================================================================
   3. STORED PROCEDURES (CON TRY...CATCH, TRANSACCIONES Y SET NOCOUNT ON)
   ============================================================================ */

-- 3.1 sp_ObtenerPortafolio
CREATE OR ALTER PROCEDURE dbo.sp_ObtenerPortafolio
    @TipoInstrumento NVARCHAR(30) = NULL,
    @Mercado         NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE @ValorDolarActual DECIMAL(18,4) = ISNULL(
            (SELECT TOP 1 Valor FROM dbo.IndicadoresEconomicos WHERE Codigo = N'DOLAR' ORDER BY Fecha DESC),
            950.0000
        );

        DECLARE @ValorUfActual DECIMAL(18,4) = ISNULL(
            (SELECT TOP 1 Valor FROM dbo.IndicadoresEconomicos WHERE Codigo = N'UF' ORDER BY Fecha DESC),
            38500.0000
        );

        SELECT
            p.PortafolioId,
            p.InstrumentoId,
            i.Simbolo,
            i.Nombre              AS NombreInstrumento,
            i.TipoInstrumento,
            i.Mercado,
            i.Moneda,
            i.Administradora,
            i.Serie,
            i.TacAnual,
            i.Sector,
            p.FechaCompra,
            p.Cantidad,
            p.PrecioCompra,
            p.MonedaCompra,
            p.MontoInvertido,
            ISNULL(hp.PrecioCierre, p.PrecioCompra) AS PrecioActual,
            hp.Fecha              AS FechaPrecioActual,
            CASE
                WHEN i.TipoInstrumento IN (N'DEPOSITO_PLAZO', N'CUENTA_AHORRO') THEN
                    CAST(p.MontoInvertido * (1.0 + (ISNULL(p.TasaPactada, ISNULL(i.TasaNominalAnual, 0)) / 100.0) * (CAST(DATEDIFF(DAY, p.FechaCompra, CAST(GETDATE() AS DATE)) AS DECIMAL(18,6)) / 365.0)) AS DECIMAL(18,2))
                ELSE
                    CAST(p.Cantidad * ISNULL(hp.PrecioCierre, p.PrecioCompra) AS DECIMAL(18,2))
            END AS ValorActualMonedaOrigen,
            CASE
                WHEN p.MonedaCompra = N'USD' THEN
                    CAST(p.MontoInvertido * @ValorDolarActual AS DECIMAL(18,2))
                WHEN p.MonedaCompra = N'UF' THEN
                    CAST(p.MontoInvertido * @ValorUfActual AS DECIMAL(18,2))
                ELSE
                    p.MontoInvertido
            END AS MontoInvertidoClp,
            CASE
                WHEN p.MonedaCompra = N'USD' THEN
                    CAST((p.Cantidad * ISNULL(hp.PrecioCierre, p.PrecioCompra)) * @ValorDolarActual AS DECIMAL(18,2))
                WHEN p.MonedaCompra = N'UF' THEN
                    CAST((
                        CASE
                            WHEN i.TipoInstrumento IN (N'DEPOSITO_PLAZO', N'CUENTA_AHORRO') THEN
                                p.MontoInvertido * (1.0 + (ISNULL(p.TasaPactada, ISNULL(i.TasaNominalAnual, 0)) / 100.0) * (CAST(DATEDIFF(DAY, p.FechaCompra, CAST(GETDATE() AS DATE)) AS DECIMAL(18,6)) / 365.0))
                            ELSE
                                p.Cantidad * ISNULL(hp.PrecioCierre, p.PrecioCompra)
                        END
                    ) * @ValorUfActual AS DECIMAL(18,2))
                ELSE
                    CASE
                        WHEN i.TipoInstrumento IN (N'DEPOSITO_PLAZO', N'CUENTA_AHORRO') THEN
                            CAST(p.MontoInvertido * (1.0 + (ISNULL(p.TasaPactada, ISNULL(i.TasaNominalAnual, 0)) / 100.0) * (CAST(DATEDIFF(DAY, p.FechaCompra, CAST(GETDATE() AS DATE)) AS DECIMAL(18,6)) / 365.0)) AS DECIMAL(18,2))
                        ELSE
                            CAST(p.Cantidad * ISNULL(hp.PrecioCierre, p.PrecioCompra) AS DECIMAL(18,2))
                    END
            END AS ValorActualClp,
            p.TasaPactada,
            p.PlazoDias,
            p.FechaVencimiento,
            p.Notas,
            p.Activo,
            p.FechaRegistro
        FROM dbo.Portafolio p
        INNER JOIN dbo.Instrumentos i ON i.InstrumentoId = p.InstrumentoId
        OUTER APPLY (
            SELECT TOP 1 h.PrecioCierre, h.Fecha
            FROM dbo.HistoricoPrecios h
            WHERE h.InstrumentoId = p.InstrumentoId
            ORDER BY h.Fecha DESC
        ) hp
        WHERE p.Activo = 1
          AND i.Activo = 1
          AND (@TipoInstrumento IS NULL OR i.TipoInstrumento = @TipoInstrumento)
          AND (@Mercado IS NULL OR i.Mercado = @Mercado)
        ORDER BY p.FechaCompra DESC, p.PortafolioId DESC;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();
        RAISERROR(@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
GO

-- 3.2 sp_RegistrarInversion
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarInversion
    @InstrumentoId     INT,
    @FechaCompra       DATE,
    @Cantidad          DECIMAL(18,6),
    @PrecioCompra      DECIMAL(18,6),
    @MonedaCompra      NVARCHAR(10)  = N'CLP',
    @TasaPactada       DECIMAL(8,4)  = NULL,
    @PlazoDias         INT           = NULL,
    @Notas             NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Instrumentos WHERE InstrumentoId = @InstrumentoId AND Activo = 1)
        BEGIN
            THROW 50001, N'El instrumento especificado no existe o se encuentra inactivo.', 1;
        END

        IF (@Cantidad <= 0 OR @PrecioCompra <= 0)
        BEGIN
            THROW 50002, N'La cantidad y el precio de compra deben ser mayores a cero.', 1;
        END

        DECLARE @MontoInvertido DECIMAL(18,2) = CAST(@Cantidad * @PrecioCompra AS DECIMAL(18,2));
        DECLARE @FechaVencimiento DATE = CASE
            WHEN @PlazoDias IS NOT NULL AND @PlazoDias > 0 THEN DATEADD(DAY, @PlazoDias, @FechaCompra)
            ELSE NULL
        END;

        INSERT INTO dbo.Portafolio
        (
            InstrumentoId,
            FechaCompra,
            Cantidad,
            PrecioCompra,
            MonedaCompra,
            MontoInvertido,
            TasaPactada,
            PlazoDias,
            FechaVencimiento,
            Notas,
            Activo
        )
        VALUES
        (
            @InstrumentoId,
            @FechaCompra,
            @Cantidad,
            @PrecioCompra,
            @MonedaCompra,
            @MontoInvertido,
            @TasaPactada,
            @PlazoDias,
            @FechaVencimiento,
            @Notas,
            1
        );

        DECLARE @NuevoPortafolioId INT = CAST(SCOPE_IDENTITY() AS INT);

        -- Garantizar al menos un registro base en histórico si el instrumento no posee precios aún
        IF NOT EXISTS (SELECT 1 FROM dbo.HistoricoPrecios WHERE InstrumentoId = @InstrumentoId)
        BEGIN
            INSERT INTO dbo.HistoricoPrecios
            (
                InstrumentoId,
                Fecha,
                PrecioApertura,
                PrecioMaximo,
                PrecioMinimo,
                PrecioCierre,
                Volumen,
                Fuente
            )
            VALUES
            (
                @InstrumentoId,
                @FechaCompra,
                @PrecioCompra,
                @PrecioCompra,
                @PrecioCompra,
                @PrecioCompra,
                0,
                N'REGISTRO_INVERSION'
            );
        END

        COMMIT TRANSACTION;

        SELECT
            p.PortafolioId,
            p.InstrumentoId,
            i.Simbolo,
            i.Nombre AS NombreInstrumento,
            i.TipoInstrumento,
            i.Mercado,
            i.Moneda,
            p.FechaCompra,
            p.Cantidad,
            p.PrecioCompra,
            p.MonedaCompra,
            p.MontoInvertido,
            p.TasaPactada,
            p.PlazoDias,
            p.FechaVencimiento,
            p.Notas,
            p.FechaRegistro
        FROM dbo.Portafolio p
        INNER JOIN dbo.Instrumentos i ON i.InstrumentoId = p.InstrumentoId
        WHERE p.PortafolioId = @NuevoPortafolioId;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();
        RAISERROR(@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
GO

-- 3.3 sp_GuardarHistoricoPrecio
CREATE OR ALTER PROCEDURE dbo.sp_GuardarHistoricoPrecio
    @InstrumentoId   INT           = NULL,
    @Simbolo         NVARCHAR(30)  = NULL,
    @Fecha           DATE,
    @PrecioApertura  DECIMAL(18,6),
    @PrecioMaximo    DECIMAL(18,6),
    @PrecioMinimo    DECIMAL(18,6),
    @PrecioCierre    DECIMAL(18,6),
    @Volumen         BIGINT        = 0,
    @Fuente          NVARCHAR(60)  = N'API_EXTERNA'
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @InstrumentoId IS NULL AND @Simbolo IS NOT NULL
        BEGIN
            SELECT @InstrumentoId = InstrumentoId
            FROM dbo.Instrumentos
            WHERE Simbolo = @Simbolo AND Activo = 1;
        END

        IF @InstrumentoId IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Instrumentos WHERE InstrumentoId = @InstrumentoId)
        BEGIN
            THROW 50003, N'No se encontró el instrumento especificado para guardar el histórico de precios.', 1;
        END

        IF @PrecioCierre <= 0
        BEGIN
            THROW 50004, N'El precio de cierre debe ser mayor a cero.', 1;
        END

        DECLARE @HistoricoId BIGINT;

        IF EXISTS (SELECT 1 FROM dbo.HistoricoPrecios WHERE InstrumentoId = @InstrumentoId AND Fecha = @Fecha)
        BEGIN
            UPDATE dbo.HistoricoPrecios
            SET PrecioApertura = @PrecioApertura,
                PrecioMaximo   = @PrecioMaximo,
                PrecioMinimo   = @PrecioMinimo,
                PrecioCierre   = @PrecioCierre,
                Volumen        = @Volumen,
                Fuente         = @Fuente,
                FechaRegistro  = SYSUTCDATETIME()
            WHERE InstrumentoId = @InstrumentoId
              AND Fecha = @Fecha;

            SELECT @HistoricoId = HistoricoId
            FROM dbo.HistoricoPrecios
            WHERE InstrumentoId = @InstrumentoId
              AND Fecha = @Fecha;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.HistoricoPrecios
            (
                InstrumentoId,
                Fecha,
                PrecioApertura,
                PrecioMaximo,
                PrecioMinimo,
                PrecioCierre,
                Volumen,
                Fuente
            )
            VALUES
            (
                @InstrumentoId,
                @Fecha,
                @PrecioApertura,
                @PrecioMaximo,
                @PrecioMinimo,
                @PrecioCierre,
                @Volumen,
                @Fuente
            );

            SET @HistoricoId = CAST(SCOPE_IDENTITY() AS BIGINT);
        END

        COMMIT TRANSACTION;

        SELECT
            HistoricoId,
            InstrumentoId,
            Fecha,
            PrecioApertura,
            PrecioMaximo,
            PrecioMinimo,
            PrecioCierre,
            Volumen,
            Fuente,
            FechaRegistro
        FROM dbo.HistoricoPrecios
        WHERE HistoricoId = @HistoricoId;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();
        RAISERROR(@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
GO

-- 3.4 sp_ObtenerAnalisisComparativo
CREATE OR ALTER PROCEDURE dbo.sp_ObtenerAnalisisComparativo
    @TipoInstrumento NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE @UfActual DECIMAL(18,4) = ISNULL(
            (SELECT TOP 1 Valor FROM dbo.IndicadoresEconomicos WHERE Codigo = N'UF' ORDER BY Fecha DESC),
            38500.0000
        );

        DECLARE @UfHace365 DECIMAL(18,4) = ISNULL(
            (SELECT TOP 1 Valor FROM dbo.IndicadoresEconomicos WHERE Codigo = N'UF' AND Fecha <= DATEADD(DAY, -330, CAST(GETDATE() AS DATE)) ORDER BY Fecha DESC),
            @UfActual / 1.0420
        );

        DECLARE @TpmActual DECIMAL(18,4) = ISNULL(
            (SELECT TOP 1 Valor FROM dbo.IndicadoresEconomicos WHERE Codigo = N'TPM' ORDER BY Fecha DESC),
            5.0000
        );

        DECLARE @VariacionUfAnual DECIMAL(10,4) = CASE
            WHEN @UfHace365 > 0 THEN CAST(((@UfActual - @UfHace365) / @UfHace365) * 100.0 AS DECIMAL(10,4))
            ELSE 4.2000
        END;

        SELECT
            i.InstrumentoId,
            i.Simbolo,
            i.Nombre,
            i.TipoInstrumento,
            i.Mercado,
            i.Moneda,
            i.Administradora,
            i.Serie,
            i.TacAnual,
            i.TasaNominalAnual,
            i.PlazoDias,
            i.Sector,
            ISNULL(pActual.PrecioCierre, 0) AS PrecioActual,
            pActual.Fecha                   AS FechaUltimoPrecio,
            p30.PrecioCierre                AS PrecioHace30Dias,
            p60.PrecioCierre                AS PrecioHace60Dias,
            CASE
                WHEN i.TipoInstrumento IN (N'DEPOSITO_PLAZO', N'CUENTA_AHORRO') THEN
                    ISNULL(i.TasaNominalAnual, 0)
                WHEN p30.PrecioCierre IS NOT NULL AND p30.PrecioCierre > 0 THEN
                    CAST(((pActual.PrecioCierre - p30.PrecioCierre) / p30.PrecioCierre) * 100.0 AS DECIMAL(10,4))
                ELSE 0
            END AS Rentabilidad30Dias,
            CASE
                WHEN i.TipoInstrumento IN (N'DEPOSITO_PLAZO', N'CUENTA_AHORRO') THEN
                    CASE
                        WHEN i.Moneda = N'UF' THEN CAST(ISNULL(i.TasaNominalAnual, 0) + @VariacionUfAnual AS DECIMAL(10,4))
                        ELSE ISNULL(i.TasaNominalAnual, 0)
                    END
                WHEN pInicio.PrecioCierre IS NOT NULL AND pInicio.PrecioCierre > 0 AND DATEDIFF(DAY, pInicio.Fecha, pActual.Fecha) > 0 THEN
                    CAST((POWER(CAST(pActual.PrecioCierre / pInicio.PrecioCierre AS FLOAT), 365.0 / CAST(DATEDIFF(DAY, pInicio.Fecha, pActual.Fecha) AS FLOAT)) - 1.0) * 100.0 AS DECIMAL(10,4))
                ELSE 0
            END AS RentabilidadNominalAnualizada,
            @VariacionUfAnual AS VariacionUfAnual,
            @TpmActual        AS TpmActual,
            CASE
                WHEN i.TipoInstrumento IN (N'DEPOSITO_PLAZO', N'CUENTA_AHORRO') AND i.Moneda = N'UF' THEN
                    ISNULL(i.TasaNominalAnual, 0)
                WHEN i.TipoInstrumento IN (N'DEPOSITO_PLAZO', N'CUENTA_AHORRO') THEN
                    CAST((((1.0 + ISNULL(i.TasaNominalAnual, 0) / 100.0) / (1.0 + @VariacionUfAnual / 100.0)) - 1.0) * 100.0 AS DECIMAL(10,4))
                WHEN pInicio.PrecioCierre IS NOT NULL AND pInicio.PrecioCierre > 0 AND DATEDIFF(DAY, pInicio.Fecha, pActual.Fecha) > 0 THEN
                    CAST((((POWER(CAST(pActual.PrecioCierre / pInicio.PrecioCierre AS FLOAT), 365.0 / CAST(DATEDIFF(DAY, pInicio.Fecha, pActual.Fecha) AS FLOAT))) / (1.0 + @VariacionUfAnual / 100.0)) - 1.0) * 100.0 AS DECIMAL(10,4))
                ELSE 0
            END AS RentabilidadRealVsUf
        FROM dbo.Instrumentos i
        OUTER APPLY (
            SELECT TOP 1 h.PrecioCierre, h.Fecha
            FROM dbo.HistoricoPrecios h
            WHERE h.InstrumentoId = i.InstrumentoId
            ORDER BY h.Fecha DESC
        ) pActual
        OUTER APPLY (
            SELECT TOP 1 h.PrecioCierre
            FROM dbo.HistoricoPrecios h
            WHERE h.InstrumentoId = i.InstrumentoId
              AND h.Fecha <= DATEADD(DAY, -30, ISNULL(pActual.Fecha, CAST(GETDATE() AS DATE)))
            ORDER BY h.Fecha DESC
        ) p30
        OUTER APPLY (
            SELECT TOP 1 h.PrecioCierre
            FROM dbo.HistoricoPrecios h
            WHERE h.InstrumentoId = i.InstrumentoId
              AND h.Fecha <= DATEADD(DAY, -60, ISNULL(pActual.Fecha, CAST(GETDATE() AS DATE)))
            ORDER BY h.Fecha DESC
        ) p60
        OUTER APPLY (
            SELECT TOP 1 h.PrecioCierre, h.Fecha
            FROM dbo.HistoricoPrecios h
            WHERE h.InstrumentoId = i.InstrumentoId
            ORDER BY h.Fecha ASC
        ) pInicio
        WHERE i.Activo = 1
          AND (@TipoInstrumento IS NULL OR i.TipoInstrumento = @TipoInstrumento)
        ORDER BY i.TipoInstrumento, RentabilidadRealVsUf DESC;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();
        RAISERROR(@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
GO

-- 3.5 sp_ObtenerInstrumentos
CREATE OR ALTER PROCEDURE dbo.sp_ObtenerInstrumentos
    @TipoInstrumento NVARCHAR(30) = NULL,
    @Mercado         NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT
            InstrumentoId,
            Simbolo,
            Nombre,
            TipoInstrumento,
            Mercado,
            Moneda,
            Administradora,
            Serie,
            TacAnual,
            TasaNominalAnual,
            PlazoDias,
            Sector,
            Activo,
            FechaCreacion
        FROM dbo.Instrumentos
        WHERE Activo = 1
          AND (@TipoInstrumento IS NULL OR TipoInstrumento = @TipoInstrumento)
          AND (@Mercado IS NULL OR Mercado = @Mercado)
        ORDER BY TipoInstrumento, Mercado, Simbolo;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();
        RAISERROR(@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
GO

-- 3.6 sp_ObtenerHistoricoPrecios
CREATE OR ALTER PROCEDURE dbo.sp_ObtenerHistoricoPrecios
    @InstrumentoId INT          = NULL,
    @Simbolo       NVARCHAR(30) = NULL,
    @Dias          INT          = 120
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @InstrumentoId IS NULL AND @Simbolo IS NOT NULL
        BEGIN
            SELECT @InstrumentoId = InstrumentoId
            FROM dbo.Instrumentos
            WHERE Simbolo = @Simbolo AND Activo = 1;
        END

        SELECT TOP (@Dias)
            h.HistoricoId,
            h.InstrumentoId,
            i.Simbolo,
            h.Fecha,
            h.PrecioApertura,
            h.PrecioMaximo,
            h.PrecioMinimo,
            h.PrecioCierre,
            h.Volumen,
            h.Fuente,
            h.FechaRegistro
        FROM dbo.HistoricoPrecios h
        INNER JOIN dbo.Instrumentos i ON i.InstrumentoId = h.InstrumentoId
        WHERE h.InstrumentoId = @InstrumentoId
        ORDER BY h.Fecha DESC;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();
        RAISERROR(@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
GO

-- 3.7 sp_ObtenerIndicadoresRecientes
CREATE OR ALTER PROCEDURE dbo.sp_ObtenerIndicadoresRecientes
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        ;WITH Ranked AS (
            SELECT
                IndicadorId,
                Codigo,
                Nombre,
                UnidadMedida,
                Fecha,
                Valor,
                VariacionDiaria,
                Fuente,
                FechaRegistro,
                ROW_NUMBER() OVER (PARTITION BY Codigo ORDER BY Fecha DESC) AS Rn
            FROM dbo.IndicadoresEconomicos
        )
        SELECT
            r.IndicadorId,
            r.Codigo,
            r.Nombre,
            r.UnidadMedida,
            r.Fecha,
            r.Valor,
            r.VariacionDiaria,
            r.Fuente,
            r.FechaRegistro
        FROM Ranked r
        WHERE r.Rn = 1
        ORDER BY
            CASE r.Codigo
                WHEN N'UF' THEN 1
                WHEN N'TPM' THEN 2
                WHEN N'DOLAR' THEN 3
                ELSE 4
            END;
    END TRY
    BEGIN CATCH
        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();
        RAISERROR(@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
GO

-- 3.8 sp_GuardarIndicadorEconomico
CREATE OR ALTER PROCEDURE dbo.sp_GuardarIndicadorEconomico
    @Codigo          NVARCHAR(20),
    @Nombre          NVARCHAR(100),
    @UnidadMedida    NVARCHAR(30),
    @Fecha           DATE,
    @Valor           DECIMAL(18,4),
    @VariacionDiaria DECIMAL(10,4) = NULL,
    @Fuente          NVARCHAR(60)  = N'mindicador.cl'
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @VariacionDiaria IS NULL
        BEGIN
            DECLARE @ValorAnterior DECIMAL(18,4);
            SELECT TOP 1 @ValorAnterior = Valor
            FROM dbo.IndicadoresEconomicos
            WHERE Codigo = @Codigo AND Fecha < @Fecha
            ORDER BY Fecha DESC;

            IF @ValorAnterior IS NOT NULL AND @ValorAnterior > 0
                SET @VariacionDiaria = CAST(((@Valor - @ValorAnterior) / @ValorAnterior) * 100.0 AS DECIMAL(10,4));
            ELSE
                SET @VariacionDiaria = 0;
        END

        DECLARE @IndicadorId INT;

        IF EXISTS (SELECT 1 FROM dbo.IndicadoresEconomicos WHERE Codigo = @Codigo AND Fecha = @Fecha)
        BEGIN
            UPDATE dbo.IndicadoresEconomicos
            SET Nombre          = @Nombre,
                UnidadMedida    = @UnidadMedida,
                Valor           = @Valor,
                VariacionDiaria = @VariacionDiaria,
                Fuente          = @Fuente,
                FechaRegistro   = SYSUTCDATETIME()
            WHERE Codigo = @Codigo AND Fecha = @Fecha;

            SELECT @IndicadorId = IndicadorId
            FROM dbo.IndicadoresEconomicos
            WHERE Codigo = @Codigo AND Fecha = @Fecha;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.IndicadoresEconomicos
            (
                Codigo,
                Nombre,
                UnidadMedida,
                Fecha,
                Valor,
                VariacionDiaria,
                Fuente
            )
            VALUES
            (
                @Codigo,
                @Nombre,
                @UnidadMedida,
                @Fecha,
                @Valor,
                @VariacionDiaria,
                @Fuente
            );

            SET @IndicadorId = CAST(SCOPE_IDENTITY() AS INT);
        END

        COMMIT TRANSACTION;

        SELECT
            IndicadorId,
            Codigo,
            Nombre,
            UnidadMedida,
            Fecha,
            Valor,
            VariacionDiaria,
            Fuente,
            FechaRegistro
        FROM dbo.IndicadoresEconomicos
        WHERE IndicadorId = @IndicadorId;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();
        RAISERROR(@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
GO

-- 3.9 sp_EliminarInversion
CREATE OR ALTER PROCEDURE dbo.sp_EliminarInversion
    @PortafolioId INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Portafolio WHERE PortafolioId = @PortafolioId AND Activo = 1)
        BEGIN
            THROW 50005, N'La inversión solicitada no existe o ya fue eliminada.', 1;
        END

        UPDATE dbo.Portafolio
        SET Activo = 0
        WHERE PortafolioId = @PortafolioId;

        COMMIT TRANSACTION;

        SELECT @PortafolioId AS PortafolioId, CAST(1 AS BIT) AS Eliminado;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();
        RAISERROR(@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
GO
