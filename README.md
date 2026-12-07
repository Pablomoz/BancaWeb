# BancaWeb — Plataforma de Consolidación y Análisis Financiero (Chile & EE. UU.)

**BancaWeb** es una aplicación financiera Full-Stack orientada a consolidar y analizar inversiones en **Chile y Estados Unidos** (Acciones, Fondos Mutuos y Depósitos a Plazo), comparando su desempeño real frente a los principales indicadores económicos chilenos (**UF**, **TPM** y **Dólar Observado**).

---

## Arquitectura del Proyecto

```text
bancaweb/
├── bancawebbackend/          # ASP.NET Core Web API (.NET 9, C#, Dapper + Stored Procedures)
│   ├── Controllers/          # Endpoints RESTful limpios (inyectan solo interfaces de Servicios)
│   ├── DTOs/                 # Contratos Request/Response e indicadores calculados
│   ├── Interfaces/           # Contratos de Repositorios y Servicios
│   ├── Middleware/           # Manejo global de excepciones (ApiResponse estandarizado)
│   ├── Models/               # Entidades espejo exacto de tablas SQL Server
│   ├── Repositories/         # Acceso a datos EXCLUSIVAMENTE con Dapper y CommandType.StoredProcedure
│   ├── Services/             # Lógica de negocio, APIs externas (HttpClientFactory) y motor cuantitativo
│   ├── appsettings.json      # Configuración plantilla (sin credenciales)
│   ├── appsettings.example.json
│   └── Program.cs            # DI, HttpClientFactory, Swagger y CORS para Angular
│
├── bancawebfront/            # Frontend SPA en Angular 19 (Standalone Components, Signals, Chart.js)
│   └── src/app/
│       ├── core/models/      # Interfaces TypeScript estrictas espejo de DTOs del backend
│       ├── core/services/    # Servicios HTTP (HttpClient + RxJS + Signals)
│       └── features/dashboard/
│           ├── dashboard.component.*
│           └── components/   # KPI Cards, Portafolio, Radar Acciones, Ranking FM, Comparador DAP vs UF
│
└── database/                 # Scripts SQL Server Express
    ├── 01_BancaWeb_Schema_And_SPs.sql  # Creación DB, tablas normalizadas, índices y SPs (sp_*)
    └── 02_BancaWeb_SeedData.sql        # Datos iniciales idempotentes (instrumentos CL/US, 70d precios, indicadores)
```

---

## Stack Tecnológico

- **Backend**: ASP.NET Core Web API en **.NET 9 (C#)**
- **Acceso a Datos**: **Dapper** + **Microsoft.Data.SqlClient** ejecutando exclusivamente **Stored Procedures (`sp_*`)** con `TRY...CATCH`, manejo de transacciones y `SET NOCOUNT ON` (**sin Entity Framework**).
- **Base de Datos**: Microsoft SQL Server Express (`BancaWeb`)
- **Integraciones Externas (`IHttpClientFactory`)**:
  - `mindicador.cl` — UF, TPM, Dólar Observado e IPC
  - `Finnhub` — Cotizaciones de acciones EE. UU. (configurable vía API Key)
  - `BuscaFondos / CMF` — Fondos Mutuos Chile (Series y TAC)
- **Motor Cuantitativo**:
  - Rentabilidad real frente a UF mediante ecuación de Fisher: $r_{\text{real}} = \frac{1 + r_{\text{nom}}}{1 + \Delta \text{UF}} - 1$
  - Medias Móviles Simples (**SMA 20** y **SMA 50**)
  - Índice de Fuerza Relativa (**RSI 14** con suavizado de Wilder)
  - Clasificación automática de señales técnicas (**COMPRA**, **MANTENER**, **VENTA**) y ranking de eficiencia neto de TAC
- **Frontend**: **Angular 19** (Standalone Components, TypeScript estricto, Signals, RxJS, **Chart.js**)

---

## Configuración e Instalación

### 1. Base de Datos (SQL Server Express)

Ejecuta los scripts ubicados en `database/` en orden (el primero crea automáticamente la base de datos `BancaWeb` si no existe):

```powershell
sqlcmd -S "DESKTOP-TKBDNGR\SQLEXPRESS" -U soporte -P soporte -C -b -f 65001 -i "database\01_BancaWeb_Schema_And_SPs.sql"
sqlcmd -S "DESKTOP-TKBDNGR\SQLEXPRESS" -U soporte -P soporte -C -b -f 65001 -i "database\02_BancaWeb_SeedData.sql"
```

### 2. Backend (`bancawebbackend`)

1. Copia `bancawebbackend/appsettings.example.json` como `bancawebbackend/appsettings.Development.json` (archivo excluido en `.gitignore`) y configura tu cadena de conexión local y API Key de Finnhub (opcional):

```json
{
  "ConnectionStrings": {
    "BancaWebDb": "Server=DESKTOP-TKBDNGR\\SQLEXPRESS;Database=BancaWeb;User Id=soporte;Password=soporte;TrustServerCertificate=True;MultipleActiveResultSets=true;"
  },
  "ExternalApis": {
    "Finnhub": {
      "BaseUrl": "https://finnhub.io/api/v1/",
      "ApiKey": "TU_FINNHUB_API_KEY"
    }
  }
}
```

2. Restaura y ejecuta la API:

```powershell
cd bancawebbackend
dotnet restore
dotnet run
```

La API quedará disponible en:
- HTTP: `http://localhost:5150`
- Swagger UI: `http://localhost:5150/swagger`

### 3. Frontend (`bancawebfront`)

```powershell
cd bancawebfront
npm install
npm start
```

La aplicación Angular estará disponible en `http://localhost:4200`.

---

## Endpoints Principales de la API

| Método | Ruta | Descripción |
| :--- | :--- | :--- |
| `GET` | `/api/dashboard` | Vista consolidada completa (indicadores, portafolio, DAP vs UF, FM y radar) |
| `GET` | `/api/portafolio` | Posiciones del portafolio con rentabilidad nominal y real vs UF |
| `GET` | `/api/portafolio/instrumentos` | Catálogo de instrumentos financieros activos |
| `POST` | `/api/portafolio` | Registra una nueva inversión vía `sp_RegistrarInversion` |
| `DELETE` | `/api/portafolio/{id}` | Elimina (soft-delete) una posición del portafolio |
| `GET` | `/api/indicadores` | Últimos valores de UF, TPM, Dólar e IPC |
| `POST` | `/api/indicadores/sincronizar` | Sincroniza indicadores en vivo desde `mindicador.cl` |
| `GET` | `/api/analisis/depositos-vs-uf` | Comparativa de Depósitos a Plazo frente a UF y TPM |
| `POST` | `/api/analisis/depositos-vs-uf/simular` | Simulador interactivo de depósito nominal vs erosión por UF |
| `GET` | `/api/analisis/fondos-mutuos` | Ranking de Fondos Mutuos (rentabilidad neta de TAC y real vs UF) |
| `GET` | `/api/analisis/radar-acciones` | Radar técnico de acciones CL/US (SMA 20/50, RSI 14, señal) |
| `GET` | `/api/analisis/ranking-global` | Ranking transversal de todos los instrumentos frente a UF y TPM |
| `GET` | `/api/mercado/historico/{simbolo}` | Serie histórica de precios de un instrumento |
| `POST` | `/api/mercado/historico` | Inserta/actualiza un precio histórico vía `sp_GuardarHistoricoPrecio` |
| `POST` | `/api/mercado/sincronizar` | Sincronización completa de fuentes externas |
