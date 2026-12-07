/* ============================================================================
   BancaWeb - Limpieza de Datos de Prueba y Catálogo 100% Real (CMF / Bolsa)
   - Elimina históricos ficticios (SEED_*) e indicadores de prueba
   - Deja activos únicamente Fondos Mutuos con RUN + Serie oficial CMF Chile
   - Reemplaza portafolio de prueba por la posición real BancoEstado del usuario
   ============================================================================ */

USE BancaWeb;
GO

SET NOCOUNT ON;
GO

-- 1. Asegurar catálogo oficial de Fondos Mutuos sincronizables en vivo con CMF Chile (cmfchile.cl)
MERGE dbo.Instrumentos AS target
USING (VALUES
    (N'FM-BE-9765-9-WEB',  N'BancoEstado Mi Futuro Accesible (RUN 9765-9)',  N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie WEB',     0.7900, NULL, NULL, N'Deuda Mediano Plazo UF'),
    (N'FM-BE-9765-9',      N'BancoEstado Mi Futuro Accesible (RUN 9765-9)',  N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie Clásico', 0.9900, NULL, NULL, N'Deuda Mediano Plazo UF'),
    (N'FM-BE-9766-7-WEB',  N'BancoEstado Mi Futuro Conservador (RUN 9766-7)',N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie WEB',     0.9500, NULL, NULL, N'Balanceado Conservador'),
    (N'FM-BE-9766-7',      N'BancoEstado Mi Futuro Conservador (RUN 9766-7)',N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie Clásico', 1.1900, NULL, NULL, N'Balanceado Conservador'),
    (N'FM-BE-9768-3-WEB',  N'BancoEstado Mi Futuro Moderado (RUN 9768-3)',   N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie WEB',     1.1900, NULL, NULL, N'Balanceado Moderado'),
    (N'FM-BE-9768-3',      N'BancoEstado Mi Futuro Moderado (RUN 9768-3)',   N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie Clásico', 1.4900, NULL, NULL, N'Balanceado Moderado'),
    (N'FM-BESTADO-CONV',   N'BancoEstado Conveniencia (RUN 8320-8)',         N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie WEB',     0.7500, NULL, NULL, N'Mercado Monetario'),
    (N'FM-BESTADO-AHCP',   N'BancoEstado Ahorro Corto Plazo (RUN 9291-6)',   N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie A',       0.8900, NULL, NULL, N'Deuda Corto Plazo'),
    (N'FM-BESTADO-RFUT',   N'BancoEstado Renta Futura (RUN 9074-3)',         N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie A',       1.1500, NULL, NULL, N'Renta Fija Mediano Plazo'),
    (N'FM-BESTADO-ACC-CL', N'BancoEstado Acciones Nacionales (RUN 8536-7)',  N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie Clásica', 1.9500, NULL, NULL, N'Renta Variable CL'),
    (N'FM-BESTADO-PERFC',  N'BancoEstado Perfil C (RUN 8845-5)',             N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF', N'Serie Clásica', 1.4900, NULL, NULL, N'Balanceado Moderado'),
    (N'FM-FINTUAL-RISKY',  N'Fintual Risky Norris (RUN 9570-2)',             N'FONDO_MUTUO', N'CL', N'CLP', N'Fintual AGF',          N'Serie A',       1.1900, NULL, NULL, N'Balanceado Agresivo')
) AS source (Simbolo, Nombre, TipoInstrumento, Mercado, Moneda, Administradora, Serie, TacAnual, TasaNominalAnual, PlazoDias, Sector)
ON target.Simbolo = source.Simbolo
WHEN MATCHED THEN
    UPDATE SET
        Nombre         = source.Nombre,
        Administradora = source.Administradora,
        Serie          = source.Serie,
        TacAnual       = source.TacAnual,
        Sector         = source.Sector,
        Activo         = 1
WHEN NOT MATCHED THEN
    INSERT (Simbolo, Nombre, TipoInstrumento, Mercado, Moneda, Administradora, Serie, TacAnual, TasaNominalAnual, PlazoDias, Sector)
    VALUES (source.Simbolo, source.Nombre, source.TipoInstrumento, source.Mercado, source.Moneda, source.Administradora, source.Serie, source.TacAnual, source.TasaNominalAnual, source.PlazoDias, source.Sector);
GO

-- 2. Desactivar fondos mutuos antiguos de muestra que no tienen RUN oficial CMF mapeado
UPDATE dbo.Instrumentos
SET Activo = 0
WHERE TipoInstrumento = N'FONDO_MUTUO'
  AND Simbolo NOT IN (
      N'FM-BE-9765-9-WEB', N'FM-BE-9765-9',
      N'FM-BE-9766-7-WEB', N'FM-BE-9766-7',
      N'FM-BE-9768-3-WEB', N'FM-BE-9768-3',
      N'FM-BESTADO-CONV', N'FM-BESTADO-AHCP', N'FM-BESTADO-RFUT',
      N'FM-BESTADO-ACC-CL', N'FM-BESTADO-PERFC', N'FM-FINTUAL-RISKY'
  );
GO

-- 3. Eliminar TODOS los precios e indicadores ficticios de prueba
DELETE FROM dbo.HistoricoPrecios WHERE Fuente LIKE N'SEED_%';
DELETE FROM dbo.IndicadoresEconomicos;
GO

-- 4. Limpiar portafolio de prueba y registrar la posición real del usuario (BancoEstado App)
DELETE FROM dbo.Portafolio;

DECLARE @IdMiFuturoWeb INT = (SELECT InstrumentoId FROM dbo.Instrumentos WHERE Simbolo = N'FM-BE-9765-9-WEB');
DECLARE @FechaCompra DATE = '2026-12-06';

EXEC dbo.sp_RegistrarInversion
    @InstrumentoId = @IdMiFuturoWeb,
    @FechaCompra   = @FechaCompra,
    @Cantidad      = 40.0000,
    @PrecioCompra  = 1249.9986,
    @MonedaCompra  = N'CLP',
    @TasaPactada   = NULL,
    @PlazoDias     = NULL,
    @Notas         = N'Cuenta 00 - autos (BancoEstado App)';
GO
