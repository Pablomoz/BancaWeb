/* ============================================================================
   BancaWeb - Datos Iniciales (Seed Idempotente)
   Incluye Instrumentos CL/US, Indicadores Económicos, Histórico de 70 días
   para cálculo real de SMA 20/50 y RSI 14, y Portafolio de ejemplo.
   ============================================================================ */

USE BancaWeb;
GO

SET NOCOUNT ON;
GO

/* 1. INSTRUMENTOS FINANCIEROS (ACCIONES, FONDOS MUTUOS, DEPÓSITOS A PLAZO) */

MERGE dbo.Instrumentos AS target
USING (VALUES
    -- Acciones EE. UU. y Chile
    (N'AAPL',              N'Apple Inc.',                             N'ACCION',         N'US', N'USD', N'NASDAQ',              NULL,    NULL,   NULL,  NULL, N'Tecnología'),
    (N'MSFT',              N'Microsoft Corporation',                  N'ACCION',         N'US', N'USD', N'NASDAQ',              NULL,    NULL,   NULL,  NULL, N'Tecnología'),
    (N'NVDA',              N'NVIDIA Corporation',                     N'ACCION',         N'US', N'USD', N'NASDAQ',              NULL,    NULL,   NULL,  NULL, N'Semiconductores'),
    (N'SQM-B',             N'Sociedad Química y Minera de Chile S.A.',N'ACCION',         N'CL', N'CLP', N'Bolsa de Santiago',   NULL,    NULL,   NULL,  NULL, N'Minería / Litio'),
    (N'CHILE',             N'Banco de Chile',                         N'ACCION',         N'CL', N'CLP', N'Bolsa de Santiago',   NULL,    NULL,   NULL,  NULL, N'Banca'),
    (N'FALABELLA',         N'Falabella S.A.',                         N'ACCION',         N'CL', N'CLP', N'Bolsa de Santiago',   NULL,    NULL,   NULL,  NULL, N'Retail'),

    -- Fondos Mutuos Chile (CMF / BuscaFondos — incluyendo BancoEstado S.A. AGF familia Mi Futuro Series WEB y Clásica)
    (N'FM-BE-9765-9-WEB',  N'BancoEstado Mi Futuro Accesible (RUN 9765-9)', N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie WEB',     0.7900, NULL, NULL, N'Deuda Mediano Plazo UF'),
    (N'FM-BE-9765-9',      N'BancoEstado Mi Futuro Accesible (RUN 9765-9)', N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie Clásica', 0.9900, NULL, NULL, N'Deuda Mediano Plazo UF'),
    (N'FM-BE-9766-7-WEB',  N'BancoEstado Mi Futuro Conservador (RUN 9766-7)',N'FONDO_MUTUO',N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie WEB',     0.9500, NULL, NULL, N'Balanceado Conservador'),
    (N'FM-BE-9766-7',      N'BancoEstado Mi Futuro Conservador (RUN 9766-7)',N'FONDO_MUTUO',N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie Clásica', 1.1900, NULL, NULL, N'Balanceado Conservador'),
    (N'FM-BE-9768-3-WEB',  N'BancoEstado Mi Futuro Moderado (RUN 9768-3)',  N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie WEB',     1.1900, NULL, NULL, N'Balanceado Moderado'),
    (N'FM-BE-9768-3',      N'BancoEstado Mi Futuro Moderado (RUN 9768-3)',  N'FONDO_MUTUO', N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie Clásica', 1.4900, NULL, NULL, N'Balanceado Moderado'),
    (N'FM-BESTADO-CONV',   N'BancoEstado Conveniencia',               N'FONDO_MUTUO',    N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie A', 0.8500, NULL,  NULL, N'Mercado Monetario'),
    (N'FM-BESTADO-SOLIDEZ',N'BancoEstado Solidez UF',                 N'FONDO_MUTUO',    N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie A', 1.1000, NULL,  NULL, N'Renta Fija UF'),
    (N'FM-BESTADO-MOD',    N'BancoEstado Perfil Moderado',            N'FONDO_MUTUO',    N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie A', 1.5500, NULL,  NULL, N'Balanceado Moderado'),
    (N'FM-BESTADO-DIN',    N'BancoEstado Perfil Dinámico',            N'FONDO_MUTUO',    N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie A', 1.7900, NULL,  NULL, N'Balanceado Agresivo'),
    (N'FM-BESTADO-ACC-CL', N'BancoEstado Acciones Nacionales',        N'FONDO_MUTUO',    N'CL', N'CLP', N'BancoEstado S.A. AGF',N'Serie A', 1.9500, NULL,  NULL, N'Renta Variable CL'),
    (N'FM-BESTADO-ACC-US', N'BancoEstado Acciones EE. UU.',           N'FONDO_MUTUO',    N'CL', N'USD', N'BancoEstado S.A. AGF',N'Serie A', 1.6800, NULL,  NULL, N'Renta Variable EE. UU.'),
    (N'FM-BTG-ACC-CL',     N'BTG Pactual Acciones Chilenas',          N'FONDO_MUTUO',    N'CL', N'CLP', N'BTG Pactual AGF',     N'Serie A', 1.8500, NULL,  NULL, N'Renta Variable CL'),
    (N'FM-BANCHILE-UF',    N'Banchile Deuda Corporativa UF',          N'FONDO_MUTUO',    N'CL', N'CLP', N'Banchile AGF',        N'Serie B', 0.9500, NULL,  NULL, N'Renta Fija UF'),
    (N'FM-SANT-GLOBAL',    N'Santander Acciones Globales ESG',        N'FONDO_MUTUO',    N'CL', N'USD', N'Santander AGF',       N'Serie APV', 1.4500, NULL, NULL, N'Renta Variable Global'),
    (N'FM-FINTUAL-RISKY',  N'Fintual Risky Norris',                   N'FONDO_MUTUO',    N'CL', N'CLP', N'Fintual AGF',         N'Serie A', 1.1900, NULL,  NULL, N'Balanceado Agresivo'),
    (N'FM-ITAU-MM',        N'Itaú Money Market Pesos',                N'FONDO_MUTUO',    N'CL', N'CLP', N'Itaú AGF',            N'Serie F1', 0.4800, NULL, NULL, N'Mercado Monetario'),
    (N'FM-BCI-RENTA-UF',   N'BCI Deuda Nacional UF',                  N'FONDO_MUTUO',    N'CL', N'CLP', N'BCI Asset Mgmt',      N'Serie Clasica', 1.0500, NULL, NULL, N'Renta Fija UF'),
    (N'FM-SCOTIA-MOD',     N'Scotiabank Estrategia Balanceada',       N'FONDO_MUTUO',    N'CL', N'CLP', N'Scotiabank AGF',      N'Serie Clasica', 1.4200, NULL, NULL, N'Balanceado Moderado'),

    -- Cuentas de Ahorro (Reajustables en UF y CLP — BancoEstado y comparables)
    (N'AH-BESTADO-PREM-UF',N'Cuenta de Ahorro Premium (UF + Int.)',   N'CUENTA_AHORRO',  N'CL', N'UF',  N'BancoEstado',         N'Reaj. UF',NULL, 1.3500, 365, N'Ahorro Reajustable UF'),
    (N'AH-BESTADO-VIV-UF', N'Cuenta de Ahorro Vivienda (UF + Int.)',  N'CUENTA_AHORRO',  N'CL', N'UF',  N'BancoEstado',         N'Vivienda',NULL, 1.2500, 365, N'Ahorro Vivienda UF'),
    (N'AH-BESTADO-DIF-UF', N'Cuenta de Ahorro Giro Diferido (UF)',    N'CUENTA_AHORRO',  N'CL', N'UF',  N'BancoEstado',         N'Giro Dif',NULL, 1.1500, 365, N'Ahorro Plazo UF'),
    (N'AH-BESTADO-INC-UF', N'Cuenta de Ahorro Giro Incondicional',    N'CUENTA_AHORRO',  N'CL', N'UF',  N'BancoEstado',         N'Giro Inc',NULL, 0.7500, 365, N'Ahorro Liquidez UF'),
    (N'AH-BESTADO-EST-UF', N'Cuenta de Ahorro Niño / Estudios (UF)',  N'CUENTA_AHORRO',  N'CL', N'UF',  N'BancoEstado',         N'Estudios',NULL, 1.4000, 365, N'Ahorro Largo Plazo UF'),
    (N'AH-COOPEUCH-UF',    N'Cuenta de Ahorro Reajustable UF',        N'CUENTA_AHORRO',  N'CL', N'UF',  N'Coopeuch',            N'Reaj. UF',NULL, 1.5000, 365, N'Ahorro Reajustable UF'),
    (N'AH-BCHILE-UF',      N'Cuenta de Ahorro Plazo Reajustable UF',  N'CUENTA_AHORRO',  N'CL', N'UF',  N'Banco de Chile',      N'Reaj. UF',NULL, 1.1000, 365, N'Ahorro Reajustable UF'),
    (N'AH-FALABELLA-CLP',  N'Cuenta de Ahorro Digital Pesos',         N'CUENTA_AHORRO',  N'CL', N'CLP', N'Banco Falabella',     N'Digital', NULL, 4.6000, 365, N'Ahorro Pesos'),

    -- Depósitos a Plazo Chile — Principales Bancos y Cooperativas (CLP y UF)
    (N'DAP-BCHILE-30D',    N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco de Chile',      N'Fijo',    NULL, 5.1000,  30, N'Renta Fija'),
    (N'DAP-BCHILE-90D',    N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco de Chile',      N'Fijo',    NULL, 5.4000,  90, N'Renta Fija'),
    (N'DAP-BCHILE-360D-UF',N'Depósito a Plazo 360 días UF + Spread',  N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Banco de Chile',      N'UF+',     NULL, 2.1500, 360, N'Renta Fija UF'),

    (N'DAP-SANT-30D',      N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Santander',     N'Fijo',    NULL, 5.1500,  30, N'Renta Fija'),
    (N'DAP-SANT-180D',     N'Depósito a Plazo 180 días CLP',          N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Santander',     N'Fijo',    NULL, 5.6500, 180, N'Renta Fija'),
    (N'DAP-SANT-360D-UF',  N'Depósito a Plazo 360 días UF + Spread',  N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Banco Santander',     N'UF+',     NULL, 2.2000, 360, N'Renta Fija UF'),

    (N'DAP-BCI-30D',       N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco BCI',           N'Fijo',    NULL, 5.2000,  30, N'Renta Fija'),
    (N'DAP-BCI-90D',       N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco BCI',           N'Fijo',    NULL, 5.5000,  90, N'Renta Fija'),
    (N'DAP-BCI-360D-UF',   N'Depósito a Plazo 360 días UF + Spread',  N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Banco BCI',           N'UF+',     NULL, 2.3500, 360, N'Renta Fija UF'),

    (N'DAP-BESTADO-30D',   N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'BancoEstado',         N'Fijo',    NULL, 4.9500,  30, N'Renta Fija'),
    (N'DAP-BESTADO-90D',   N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'BancoEstado',         N'Fijo',    NULL, 5.2500,  90, N'Renta Fija'),
    (N'DAP-BESTADO-360D-UF',N'Depósito a Plazo 360 días UF + Spread', N'DEPOSITO_PLAZO', N'CL', N'UF',  N'BancoEstado',         N'UF+',     NULL, 2.0500, 360, N'Renta Fija UF'),

    (N'DAP-SCOTIA-30D',    N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Scotiabank Chile',    N'Fijo',    NULL, 5.1800,  30, N'Renta Fija'),
    (N'DAP-SCOTIA-90D',    N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Scotiabank Chile',    N'Fijo',    NULL, 5.4500,  90, N'Renta Fija'),
    (N'DAP-SCOTIA-360D-UF',N'Depósito a Plazo 360 días UF + Spread',  N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Scotiabank Chile',    N'UF+',     NULL, 2.2500, 360, N'Renta Fija UF'),

    (N'DAP-ITAU-30D',      N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Itaú',          N'Fijo',    NULL, 5.2200,  30, N'Renta Fija'),
    (N'DAP-ITAU-90D',      N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Itaú',          N'Fijo',    NULL, 5.5500,  90, N'Renta Fija'),
    (N'DAP-ITAU-360D-UF',  N'Depósito a Plazo 360 días UF + Spread',  N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Banco Itaú',          N'UF+',     NULL, 2.3000, 360, N'Renta Fija UF'),

    (N'DAP-BICE-30D',      N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco BICE',          N'Fijo',    NULL, 5.2800,  30, N'Renta Fija'),
    (N'DAP-BICE-90D',      N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco BICE',          N'Fijo',    NULL, 5.5800,  90, N'Renta Fija'),
    (N'DAP-BICE-360D-UF',  N'Depósito a Plazo 360 días UF + Spread',  N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Banco BICE',          N'UF+',     NULL, 2.4000, 360, N'Renta Fija UF'),

    (N'DAP-SECURITY-90D',  N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Security',      N'Fijo',    NULL, 5.6000,  90, N'Renta Fija'),
    (N'DAP-SECURITY-360-UF',N'Depósito a Plazo 360 días UF + Spread', N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Banco Security',      N'UF+',     NULL, 2.4500, 360, N'Renta Fija UF'),

    (N'DAP-CONSORCIO-30D', N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Consorcio',     N'Fijo',    NULL, 5.5200,  30, N'Renta Fija'),
    (N'DAP-CONSORCIO-90D', N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Consorcio',     N'Fijo',    NULL, 5.8500,  90, N'Renta Fija'),
    (N'DAP-CONSORCIO-360UF',N'Depósito a Plazo 360 días UF + Spread', N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Banco Consorcio',     N'UF+',     NULL, 2.6500, 360, N'Renta Fija UF'),

    (N'DAP-FALABELLA-30D', N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Falabella',     N'Fijo',    NULL, 5.4500,  30, N'Renta Fija'),
    (N'DAP-FALABELLA-90D', N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Falabella',     N'Fijo',    NULL, 5.7500,  90, N'Renta Fija'),
    (N'DAP-FALABELLA-180D',N'Depósito a Plazo 180 días CLP',          N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Falabella',     N'Fijo',    NULL, 5.8800, 180, N'Renta Fija'),

    (N'DAP-RIPLEY-30D',    N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Ripley',        N'Fijo',    NULL, 5.4800,  30, N'Renta Fija'),
    (N'DAP-RIPLEY-90D',    N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Ripley',        N'Fijo',    NULL, 5.7800,  90, N'Renta Fija'),
    (N'DAP-RIPLEY-180D',   N'Depósito a Plazo 180 días CLP',          N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Ripley',        N'Fijo',    NULL, 5.9200, 180, N'Renta Fija'),

    (N'DAP-BINTER-90D',    N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco Internacional', N'Fijo',    NULL, 5.8200,  90, N'Renta Fija'),
    (N'DAP-BINTER-360D-UF',N'Depósito a Plazo 360 días UF + Spread',  N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Banco Internacional', N'UF+',     NULL, 2.7000, 360, N'Renta Fija UF'),

    (N'DAP-BTG-90D',       N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Banco BTG Pactual',   N'Fijo',    NULL, 5.7000,  90, N'Renta Fija'),
    (N'DAP-BTG-360D-UF',   N'Depósito a Plazo 360 días UF + Spread',  N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Banco BTG Pactual',   N'UF+',     NULL, 2.5500, 360, N'Renta Fija UF'),

    (N'DAP-COOPEUCH-30D',  N'Depósito a Plazo 30 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Coopeuch',            N'Fijo',    NULL, 5.5500,  30, N'Renta Fija'),
    (N'DAP-COOPEUCH-90D',  N'Depósito a Plazo 90 días CLP',           N'DEPOSITO_PLAZO', N'CL', N'CLP', N'Coopeuch',            N'Fijo',    NULL, 5.9000,  90, N'Renta Fija'),
    (N'DAP-COOPEUCH-360UF',N'Depósito a Plazo 360 días UF + Spread',  N'DEPOSITO_PLAZO', N'CL', N'UF',  N'Coopeuch',            N'UF+',     NULL, 2.7500, 360, N'Renta Fija UF')
) AS source (Simbolo, Nombre, TipoInstrumento, Mercado, Moneda, Administradora, Serie, TacAnual, TasaNominalAnual, PlazoDias, Sector)
ON target.Simbolo = source.Simbolo
WHEN MATCHED THEN
    UPDATE SET
        Nombre           = source.Nombre,
        Administradora   = source.Administradora,
        Serie            = source.Serie,
        TacAnual         = source.TacAnual,
        TasaNominalAnual = source.TasaNominalAnual,
        PlazoDias        = source.PlazoDias,
        Sector           = source.Sector,
        Activo           = 1
WHEN NOT MATCHED THEN
    INSERT (Simbolo, Nombre, TipoInstrumento, Mercado, Moneda, Administradora, Serie, TacAnual, TasaNominalAnual, PlazoDias, Sector)
    VALUES (source.Simbolo, source.Nombre, source.TipoInstrumento, source.Mercado, source.Moneda, source.Administradora, source.Serie, source.TacAnual, source.TasaNominalAnual, source.PlazoDias, source.Sector);
GO

/* 2. INDICADORES ECONÓMICOS BASE (UF hace 1 año y valores actuales para benchmark real) */

DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
DECLARE @HaceUnAnio DATE = DATEADD(DAY, -365, @Hoy);
DECLARE @Ayer DATE = DATEADD(DAY, -1, @Hoy);

-- UF hace 1 año (variación anual ~4.25%)
EXEC dbo.sp_GuardarIndicadorEconomico N'UF',    N'Unidad de Fomento (UF)',         N'CLP', @HaceUnAnio, 37095.5000,  0.0110, N'mindicador.cl';
EXEC dbo.sp_GuardarIndicadorEconomico N'UF',    N'Unidad de Fomento (UF)',         N'CLP', @Ayer,       38658.1200,  0.0120, N'mindicador.cl';
EXEC dbo.sp_GuardarIndicadorEconomico N'UF',    N'Unidad de Fomento (UF)',         N'CLP', @Hoy,        38672.4500,  0.0371, N'mindicador.cl';

-- TPM (Tasa de Política Monetaria)
EXEC dbo.sp_GuardarIndicadorEconomico N'TPM',   N'Tasa de Política Monetaria',     N'%',   @Ayer,           5.0000,  0.0000, N'mindicador.cl';
EXEC dbo.sp_GuardarIndicadorEconomico N'TPM',   N'Tasa de Política Monetaria',     N'%',   @Hoy,            5.0000,  0.0000, N'mindicador.cl';

-- Dólar Observado
EXEC dbo.sp_GuardarIndicadorEconomico N'DOLAR', N'Dólar Observado',                N'CLP', @Ayer,         964.2000,  0.3500, N'mindicador.cl';
EXEC dbo.sp_GuardarIndicadorEconomico N'DOLAR', N'Dólar Observado',                N'CLP', @Hoy,          968.4500,  0.4408, N'mindicador.cl';

-- IPC mensual referencial
EXEC dbo.sp_GuardarIndicadorEconomico N'IPC',   N'Índice de Precios al Consumidor',N'%',   @Hoy,            0.4000,  0.0000, N'mindicador.cl';
GO

/* 3. HISTÓRICO DE PRECIOS (70 DÍAS) PARA CÁLCULO REAL DE SMA 20, SMA 50 Y RSI 14 */

DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
DECLARE @d INT = 69;

WHILE @d >= 0
BEGIN
    DECLARE @Fecha DATE = DATEADD(DAY, -@d, @Hoy);
    DECLARE @t FLOAT = CAST(69 - @d AS FLOAT); -- 0 a 69

    -- AAPL (Tendencia alcista moderada -> COMPRA)
    DECLARE @pAAPL DECIMAL(18,4) = CAST(208.0 + (@t * 0.42) + SIN(@t * 0.35) * 3.2 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'AAPL', @Fecha, @pAAPL, @pAAPL, @pAAPL, @pAAPL, 48500000, N'SEED_FINNHUB';

    -- MSFT (Tendencia alcista estable -> COMPRA / MANTENER)
    DECLARE @pMSFT DECIMAL(18,4) = CAST(412.0 + (@t * 0.55) + COS(@t * 0.25) * 4.5 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'MSFT', @Fecha, @pMSFT, @pMSFT, @pMSFT, @pMSFT, 24100000, N'SEED_FINNHUB';

    -- NVDA (Fuerte rally reciente con RSI alto -> VENTA / SOBRECOMPRA o COMPRA)
    DECLARE @pNVDA DECIMAL(18,4) = CAST(112.0 + (@t * 0.48) + CASE WHEN @t > 55 THEN (@t - 55) * 1.45 ELSE SIN(@t * 0.4) * 2.5 END AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'NVDA', @Fecha, @pNVDA, @pNVDA, @pNVDA, @pNVDA, 62300000, N'SEED_FINNHUB';

    -- SQM-B (Corrección bajista -> VENTA / SOBREVENTA)
    DECLARE @pSQM DECIMAL(18,4) = CAST(41200.0 - (@t * 95.0) + SIN(@t * 0.3) * 650.0 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'SQM-B', @Fecha, @pSQM, @pSQM, @pSQM, @pSQM, 420000, N'SEED_BCS';

    -- CHILE (Banco de Chile: tendencia alcista consistente -> COMPRA)
    DECLARE @pCHILE DECIMAL(18,4) = CAST(106.5 + (@t * 0.24) + SIN(@t * 0.28) * 1.4 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'CHILE', @Fecha, @pCHILE, @pCHILE, @pCHILE, @pCHILE, 19500000, N'SEED_BCS';

    -- FALABELLA (Lateral / consolidación -> MANTENER)
    DECLARE @pFALA DECIMAL(18,4) = CAST(3180.0 + (@t * 2.2) + SIN(@t * 0.45) * 75.0 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FALABELLA', @Fecha, @pFALA, @pFALA, @pFALA, @pFALA, 2100000, N'SEED_BCS';

    -- Fondos Mutuos (Valor Cuota diario)
    DECLARE @pFMBtg DECIMAL(18,4)  = CAST(1420.0 + (@t * 3.15) + SIN(@t * 0.2) * 12.0 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BTG-ACC-CL', @Fecha, @pFMBtg, @pFMBtg, @pFMBtg, @pFMBtg, 0, N'SEED_CMF';

    DECLARE @pFMBan DECIMAL(18,4)  = CAST(2180.0 + (@t * 2.10) + SIN(@t * 0.1) * 4.0 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BANCHILE-UF', @Fecha, @pFMBan, @pFMBan, @pFMBan, @pFMBan, 0, N'SEED_CMF';

    DECLARE @pFMSant DECIMAL(18,4) = CAST(128.5 + (@t * 0.31) + COS(@t * 0.22) * 1.1 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-SANT-GLOBAL', @Fecha, @pFMSant, @pFMSant, @pFMSant, @pFMSant, 0, N'SEED_CMF';

    DECLARE @pFMFint DECIMAL(18,4) = CAST(1850.0 + (@t * 4.25) + SIN(@t * 0.28) * 18.0 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-FINTUAL-RISKY', @Fecha, @pFMFint, @pFMFint, @pFMFint, @pFMFint, 0, N'SEED_CMF';

    DECLARE @pFMItau DECIMAL(18,4) = CAST(1045.0 + (@t * 0.72) AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-ITAU-MM', @Fecha, @pFMItau, @pFMItau, @pFMItau, @pFMItau, 0, N'SEED_CMF';

    -- Fondos Mutuos BancoEstado S.A. AGF (Familia Mi Futuro Series WEB y Clásica) + BCI + Scotiabank (Valor Cuota diario)
    DECLARE @pBEMfAccWeb DECIMAL(18,4) = CAST(1362.0 + (@t * 1.54) + SIN(@t * 0.14) * 2.8 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BE-9765-9-WEB', @Fecha, @pBEMfAccWeb, @pBEMfAccWeb, @pBEMfAccWeb, @pBEMfAccWeb, 0, N'SEED_CMF';

    DECLARE @pBEMfAcc DECIMAL(18,4) = CAST(1345.0 + (@t * 1.48) + SIN(@t * 0.14) * 2.8 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BE-9765-9', @Fecha, @pBEMfAcc, @pBEMfAcc, @pBEMfAcc, @pBEMfAcc, 0, N'SEED_CMF';

    DECLARE @pBEMfConWeb DECIMAL(18,4) = CAST(1430.0 + (@t * 1.79) + SIN(@t * 0.16) * 4.2 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BE-9766-7-WEB', @Fecha, @pBEMfConWeb, @pBEMfConWeb, @pBEMfConWeb, @pBEMfConWeb, 0, N'SEED_CMF';

    DECLARE @pBEMfCon DECIMAL(18,4) = CAST(1412.0 + (@t * 1.72) + SIN(@t * 0.16) * 4.2 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BE-9766-7', @Fecha, @pBEMfCon, @pBEMfCon, @pBEMfCon, @pBEMfCon, 0, N'SEED_CMF';

    DECLARE @pBEMfModWeb DECIMAL(18,4) = CAST(1548.0 + (@t * 2.24) + COS(@t * 0.18) * 7.5 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BE-9768-3-WEB', @Fecha, @pBEMfModWeb, @pBEMfModWeb, @pBEMfModWeb, @pBEMfModWeb, 0, N'SEED_CMF';

    DECLARE @pBEMfMod DECIMAL(18,4) = CAST(1528.0 + (@t * 2.15) + COS(@t * 0.18) * 7.5 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BE-9768-3', @Fecha, @pBEMfMod, @pBEMfMod, @pBEMfMod, @pBEMfMod, 0, N'SEED_CMF';

    DECLARE @pBEConv DECIMAL(18,4) = CAST(1285.0 + (@t * 0.88) AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BESTADO-CONV', @Fecha, @pBEConv, @pBEConv, @pBEConv, @pBEConv, 0, N'SEED_CMF';

    DECLARE @pBESol DECIMAL(18,4)  = CAST(1940.0 + (@t * 1.95) + SIN(@t * 0.12) * 3.5 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BESTADO-SOLIDEZ', @Fecha, @pBESol, @pBESol, @pBESol, @pBESol, 0, N'SEED_CMF';

    DECLARE @pBEMod DECIMAL(18,4)  = CAST(1610.0 + (@t * 2.25) + SIN(@t * 0.18) * 9.0 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BESTADO-MOD', @Fecha, @pBEMod, @pBEMod, @pBEMod, @pBEMod, 0, N'SEED_CMF';

    DECLARE @pBEDin DECIMAL(18,4)  = CAST(1760.0 + (@t * 3.40) + COS(@t * 0.24) * 14.0 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BESTADO-DIN', @Fecha, @pBEDin, @pBEDin, @pBEDin, @pBEDin, 0, N'SEED_CMF';

    DECLARE @pBECl DECIMAL(18,4)   = CAST(1380.0 + (@t * 2.65) + SIN(@t * 0.25) * 11.0 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BESTADO-ACC-CL', @Fecha, @pBECl, @pBECl, @pBECl, @pBECl, 0, N'SEED_CMF';

    DECLARE @pBEUs DECIMAL(18,4)   = CAST(142.0 + (@t * 0.36) + SIN(@t * 0.22) * 1.4 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BESTADO-ACC-US', @Fecha, @pBEUs, @pBEUs, @pBEUs, @pBEUs, 0, N'SEED_CMF';

    DECLARE @pBciUf DECIMAL(18,4)  = CAST(2050.0 + (@t * 2.02) + SIN(@t * 0.11) * 3.2 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-BCI-RENTA-UF', @Fecha, @pBciUf, @pBciUf, @pBciUf, @pBciUf, 0, N'SEED_CMF';

    DECLARE @pScoMod DECIMAL(18,4) = CAST(1520.0 + (@t * 2.18) + COS(@t * 0.19) * 8.5 AS DECIMAL(18,4));
    EXEC dbo.sp_GuardarHistoricoPrecio NULL, N'FM-SCOTIA-MOD', @Fecha, @pScoMod, @pScoMod, @pScoMod, @pScoMod, 0, N'SEED_CMF';

    SET @d = @d - 1;
END
GO

/* 4. PORTAFOLIO INICIAL DE EJEMPLO (SOLO SI ESTÁ VACÍO) */

IF NOT EXISTS (SELECT 1 FROM dbo.Portafolio WHERE Activo = 1)
BEGIN
    DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
    DECLARE @F60 DATE = DATEADD(DAY, -60, @Hoy);
    DECLARE @F55 DATE = DATEADD(DAY, -55, @Hoy);
    DECLARE @F45 DATE = DATEADD(DAY, -45, @Hoy);
    DECLARE @F50 DATE = DATEADD(DAY, -50, @Hoy);
    DECLARE @F40 DATE = DATEADD(DAY, -40, @Hoy);
    DECLARE @F35 DATE = DATEADD(DAY, -35, @Hoy);
    DECLARE @F90 DATE = DATEADD(DAY, -90, @Hoy);

    DECLARE @IdAAPL INT      = (SELECT InstrumentoId FROM dbo.Instrumentos WHERE Simbolo = N'AAPL');
    DECLARE @IdMSFT INT      = (SELECT InstrumentoId FROM dbo.Instrumentos WHERE Simbolo = N'MSFT');
    DECLARE @IdCHILE INT     = (SELECT InstrumentoId FROM dbo.Instrumentos WHERE Simbolo = N'CHILE');
    DECLARE @IdFintual INT   = (SELECT InstrumentoId FROM dbo.Instrumentos WHERE Simbolo = N'FM-FINTUAL-RISKY');
    DECLARE @IdBanchile INT  = (SELECT InstrumentoId FROM dbo.Instrumentos WHERE Simbolo = N'FM-BANCHILE-UF');
    DECLARE @IdDapBchile INT = (SELECT InstrumentoId FROM dbo.Instrumentos WHERE Simbolo = N'DAP-BCHILE-90D');
    DECLARE @IdDapBciUf INT  = (SELECT InstrumentoId FROM dbo.Instrumentos WHERE Simbolo = N'DAP-BCI-360D-UF');

    EXEC dbo.sp_RegistrarInversion @IdAAPL,      @F60, 15.0,    210.50,  N'USD', NULL,   NULL, N'Posición núcleo tecnología EE. UU.';
    EXEC dbo.sp_RegistrarInversion @IdMSFT,      @F55,  8.0,    416.00,  N'USD', NULL,   NULL, N'Exposición Cloud & AI';
    EXEC dbo.sp_RegistrarInversion @IdCHILE,     @F45, 18000.0, 111.20,  N'CLP', NULL,   NULL, N'Dividendo banca chilena';
    EXEC dbo.sp_RegistrarInversion @IdFintual,   @F50, 1200.0,  1910.00, N'CLP', NULL,   NULL, N'Ahorro largo plazo Fintual';
    EXEC dbo.sp_RegistrarInversion @IdBanchile,  @F40, 1500.0,  2230.00, N'CLP', NULL,   NULL, N'Cobertura inflación en UF';
    EXEC dbo.sp_RegistrarInversion @IdDapBchile, @F35, 1.0,     3500000, N'CLP', 5.4000, 90,   N'Liquidez corto plazo';
    EXEC dbo.sp_RegistrarInversion @IdDapBciUf,  @F90, 120.0,   1.0,     N'UF',  2.3500, 360,  N'Depósito indexado a UF + 2.35%';
END
GO
