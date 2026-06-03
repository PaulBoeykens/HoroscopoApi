# Horóscopo API — Challenge Recursiva

API REST desarrollada en **.NET 8** que muestra el horóscopo diario según el signo zodiacal del usuario, incluyendo los días que restan para su próximo cumpleaños.

## Tecnologías

| Categoría | Tecnología |
|---|---|
| Framework | .NET 8 / ASP.NET Core Web API |
| ORM | Entity Framework Core 8 |
| Base de datos | SQL Server 2022 |
| Autenticación | JWT Bearer (HS256) |
| Hashing | PBKDF2-SHA256, 100.000 iteraciones, salt aleatorio |
| Validación | FluentValidation 11 |
| Documentación | Swagger / OpenAPI (Swashbuckle) |
| Tests | xUnit + Moq + FluentAssertions |
| API externa | [newastro.vercel.app](https://newastro.vercel.app) |

## Arquitectura

Clean Architecture en 4 capas con dependencias unidireccionales hacia adentro:

```
HoroscopoApi/
├── src/
│   ├── HoroscopoApi.API/            # Controllers, Middleware, Program.cs, Swagger
│   ├── HoroscopoApi.Application/    # Services, DTOs (records), Interfaces, Validators
│   ├── HoroscopoApi.Domain/         # Entidades, Enums, ZodiacCalculator, Exceptions
│   └── HoroscopoApi.Infrastructure/ # EF Core, JWT, PBKDF2, HttpClient externo
└── tests/
    └── HoroscopoApi.Tests/          # 36 tests (xUnit + Moq + FluentAssertions)
```

**Regla de dependencias:** API → Application → Domain ← Infrastructure

## Prerequisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server 2022 (o Express / LocalDB)
- dotnet-ef CLI: `dotnet tool install --global dotnet-ef --version 8.0.10`

## Configuración

Crear `src/HoroscopoApi.API/appsettings.Development.json` con los valores reales:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=HoroscopoDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "clave-segura-minimo-32-caracteres-aqui"
  }
}
```

> El archivo `appsettings.json` contiene solo placeholders y es seguro para el repositorio. Los valores sensibles van en `appsettings.Development.json` que está en `.gitignore`.

## Ejecución

### 1. Aplicar migraciones

```bash
cd HoroscopoApi
dotnet ef database update --project src/HoroscopoApi.Infrastructure --startup-project src/HoroscopoApi.API
```

> En modo **Development**, las migraciones se aplican automáticamente al iniciar la API.

### 2. Correr la API

```bash
cd src/HoroscopoApi.API
dotnet run --launch-profile http
```

- Swagger UI: **http://localhost:{puerto}/swagger**
- El puerto se asigna dinámicamente. Verificar en la consola al arrancar (línea `Now listening on: http://localhost:XXXXX`).

> **Nota:** Se usa el perfil `http` para evitar problemas con el certificado HTTPS de desarrollo. En producción se configura HTTPS con certificados reales.

### 3. Correr los tests

```bash
dotnet test
```

Resultado esperado: **36 tests, todos correctos.**

## Endpoints

### Auth (público)

| Método | Ruta | Descripción |
|---|---|---|
| `POST` | `/api/auth/register` | Registra usuario. Devuelve JWT listo para usar |
| `POST` | `/api/auth/login` | Inicia sesión. Devuelve JWT |

**Ejemplo de registro:**

```json
{
  "username": "juan123",
  "email": "juan@email.com",
  "password": "Segura123",
  "birthDate": "1990-10-05"
}
```

### Usuarios (requiere `Authorization: Bearer {token}`)

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/users/me` | Perfil del usuario autenticado |
| `PUT` | `/api/users/me` | Actualiza email / contraseña / fecha de nacimiento (el username **no es modificable**) |

### Horóscopo (requiere `Authorization: Bearer {token}`)

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/horoscope/today` | Horóscopo del día + días para el próximo cumpleaños |
| `GET` | `/api/horoscope/history` | Historial de consultas del usuario autenticado |
| `GET` | `/api/horoscope/stats` | Estadística global: signo más consultado por todos los usuarios |

**Ejemplo de respuesta `/api/horoscope/today`:**

```json
{
  "sign": "Scorpio",
  "content": "Hoy es un gran día para...",
  "date": "2026-06-03",
  "daysUntilBirthday": 163,
  "fromCache": false
}
```

## Uso con Swagger

1. Abrir **http://localhost:{puerto}/swagger**
2. Ejecutar `POST /api/auth/register` → copiar el campo `token`
3. Hacer clic en **Authorize** (🔒 arriba a la derecha)
4. Ingresar: `Bearer <token>` → **Authorize**
5. Todos los endpoints protegidos ya funcionan

## Estrategia de Caché

El endpoint `/api/horoscope/today` minimiza las llamadas a la API externa:

```
Request llegó
    ↓
¿Existe (sign, today) en HoroscopeCaches?
    ├── SÍ → devuelve cached (fromCache: true) — sin llamada externa
    └── NO → llama a newastro.vercel.app → guarda en DB → devuelve (fromCache: false)
```

**Garantía:** máximo **1 llamada por signo zodiacal por día** a la API externa.

## Decisiones de diseño

| Decisión | Justificación |
|---|---|
| Entidades con `private set` y factory methods | Invariantes protegidos — solo se modifican a través del dominio |
| `PBKDF2` con 100k iteraciones + salt aleatorio | Sin dependencias externas; estándar NIST; comparación en tiempo constante contra timing attacks |
| `MapInboundClaims = false` en JWT | Claims mantienen nombres estándar JWT sin mapeos implícitos confusos |
| `IApplicationDbContext` como interfaz | Permite tests sin MockDbSet — se usa InMemory DB directamente |
| `ClockSkew = TimeSpan.Zero` | Expiración exacta del token, sin tolerancia extra |
| `AsNoTracking()` en queries de solo lectura | Mejor rendimiento al evitar overhead del change tracker |
| `GlobalExceptionMiddleware` + ProblemDetails RFC 7807 | Respuestas de error estructuradas y estandarizadas |
| `CancellationToken` en toda la cadena async | Soporte correcto de cancelación de requests |
| `DependencyInjection.cs` por capa | Registro de dependencias encapsulado — Program.cs limpio |
| `HttpClient` directo para API externa | `IHttpClientFactory` presenta incompatibilidad con la API externa en entorno de desarrollo Windows (.NET 8). Se usa `HttpClient` con timeout explícito tomando la `BaseAddress` de la configuración. En producción se reemplazaría por `IHttpClientFactory` + Polly retry policy. |
| Zona horaria única (UTC) | Confirmado con el equipo — el sistema asume una sola zona horaria |
| `HttpClient` directo para API externa | `IHttpClientFactory` presenta incompatibilidad con la API externa en entorno de desarrollo Windows (.NET 8). Se usa `HttpClient` con timeout explícito. **Limitación conocida:** en producción bajo carga alta puede causar socket exhaustion — se resolvería reemplazando por `IHttpClientFactory` + Polly retry policy (ver Mejoras futuras). |

## Mejoras futuras

| Mejora | Justificación |
|---|---|
| `IHttpClientFactory` + Polly retry policy | Reemplazar `HttpClient` directo. Reintentos con backoff exponencial para manejar cold starts y socket exhaustion en producción |
| Rate limiting en `/api/auth/login` | Prevenir ataques de fuerza bruta |
| Refresh tokens | Sesiones de larga duración sin re-login |
| Azure Key Vault / variables de entorno | Gestión de secrets en producción |
| Paginación en historial | Escalabilidad cuando el historial crece |
| Soporte multi-zona horaria | El cliente envía su fecha local explícitamente |
