# Warmat API

API REST desarrollada en **.NET 10 (C#)** con **SQL Server 2022** y desplegada mediante **Docker Compose** para la gestión de **Warmat**, una tienda especializada en ropa y equipamiento de artes marciales mixtas (MMA) y deportes de combate.

- **Asignatura:** Desarrollo Web en Entorno Servidor — Actividad de Aprendizaje 1 (1ª Evaluación, Curso 2026–2027)
- **Centro:** Fundación San Valero — SEAS, Centro de Formación Abierta (Zaragoza)
- **Autor:** David Ortego
- **Repositorio Git:** https://github.com/DavidOrtego/WARMAT-API
- **Imagen en Docker Hub:** `davidortego/warmat-api:1.0` (https://hub.docker.com/r/davidortego/warmat-api)

---

## 1. Propósito de la aplicación

**Warmat API** permite gestionar de forma completa el catálogo de equipamiento deportivo, las disciplinas de combate, las marcas fabricantes, los clientes (competidores y aficionados) y los pedidos realizados.

La aplicación ofrece operaciones **CRUD** completas sobre cinco entidades interrelacionadas, consultas de **recursos relacionados**, **búsquedas, filtros y ordenaciones**, **endpoints estadísticos agregados**, validación de entrada, manejo centralizado de errores y pruebas automatizadas mediante una **colección de Postman**.

---

## 2. Tecnologías utilizadas

| Componente | Tecnología |
| --- | --- |
| Framework Backend | .NET 10 (ASP.NET Core Web API) |
| Lenguaje | C# |
| Acceso a datos | ADO.NET (`Microsoft.Data.SqlClient`) |
| Base de datos | Microsoft SQL Server 2022 (Docker) |
| Documentación interactiva | Swagger / OpenAPI (`Swashbuckle.AspNetCore`) |
| Contenerización y orquestación | Docker (multi-stage) y Docker Compose |
| Registro de contenedores | Docker Hub (`davidortego/warmat-api:1.0`) |
| Pruebas HTTP | Postman Collection v2.1 (41 peticiones con tests) |
| Control de versiones | Git y metodología Gitflow |

---

## 3. Arquitectura y decisiones técnicas

El proyecto sigue una **arquitectura en capas** con separación clara de responsabilidades e **inyección de dependencias** (`AddScoped` en `Program.cs`):

```text
Cliente (Swagger / Postman)
   │  HTTP + JSON (DTOs validados)
   ▼
ExceptionHandlingMiddleware   ← Captura global de errores (ProblemDetails)
   │
   ▼
Controllers/                  ← Rutas, verbos HTTP y códigos de estado (200, 201, 204, 400, 404, 409)
   │
   ▼
Service/                      ← Lógica de negocio, validaciones (FKs, email único, borrado seguro) y mapeo DTO ↔ Modelo
   │
   ▼
Repositories/                 ← Acceso a datos SQL parametrizado con Microsoft.Data.SqlClient
   │
   ▼
SQL Server (WarmatDB)
```

### Estructura de carpetas

```text
WARMAT-API/
├── Controllers/              # Controladores REST (Marcas, Disciplinas, Productos, Clientes, Pedidos, Estadisticas)
├── DTOs/                     # DTOs de entrada/salida, filtros de consulta y estadísticas
├── Models/                   # Entidades del dominio (5 modelos con relaciones y validaciones)
├── Repositories/             # Interfaces e implementaciones ADO.NET (SqlClient)
├── Service/                  # Interfaces e implementaciones de la capa de negocio
├── Middleware/               # ExceptionHandlingMiddleware (respuestas RFC 7807 ProblemDetails)
├── Database/                 # Scripts SQL idempotentes (Create_database.sql, Create_tables.sql, Seed.sql)
├── Postman/                  # Colección de Postman (Warmat-API.postman_collection.json)
├── Dockerfile                # Build multi-stage (.NET 10 SDK → ASP.NET 10 Runtime)
├── .dockerignore             # Exclusión de bin/, obj/, .git/, etc. de la imagen
├── docker-compose.yml        # Orquestación de sqlserver (3619), db-init y api (9163)
├── Program.cs                # Registro de servicios, middleware y Swagger
└── appsettings.json          # Cadena de conexión local por defecto
```

### Decisiones técnicas clave
- **Separación `Service` / `Repository`**: los servicios encapsulan reglas de negocio (existencia de claves foráneas, unicidad de email, prohibición de borrar registros con hijos asociados) sin acoplarse al acceso SQL; los repositorios ejecutan exclusivamente consultas SQL.
- **DTOs de entrada y salida**: evitan exponer directamente los modelos internos, impiden inyectar IDs en creación/edición y previenen ciclos de serialización JSON.
- **Seguridad frente a SQL Injection**: todos los valores de consultas y filtros se pasan como `SqlParameter`; en las ordenaciones dinámicas (`ORDER BY`) se aplica una **lista blanca** explícita (`switch`) para columnas y dirección (`ASC`/`DESC`).
- **Manejo centralizado de errores**: `ExceptionHandlingMiddleware` intercepta excepciones no controladas y errores específicos de SQL Server (duplicados `2627`/`2601` → `409`, integridad referencial `547` → `409`, BD no disponible → `503`, error genérico → `500`) devolviendo `ProblemDetails`.
- **Inicialización automática e idempotente en Docker**: el servicio `db-init` espera al *healthcheck* de SQL Server y ejecuta `Create_database.sql`, `Create_tables.sql` (con `IF OBJECT_ID(...) IS NULL` y `IDENTITY_CACHE = OFF`) y `Seed.sql` (con `IF NOT EXISTS`), garantizando despliegues reproducibles sin duplicar datos al reiniciar.
- **Dockerfile multi-stage**: compila con `mcr.microsoft.com/dotnet/sdk:10.0` y genera una imagen final reducida basada en `mcr.microsoft.com/dotnet/aspnet:10.0`.

---

## 4. Modelo de datos

La base de datos `WarmatDB` contiene **5 entidades interrelacionadas** con los cinco tipos de datos exigidos (`string`, `int`, `decimal`, `bool`, `DateTime`) y restricciones a nivel de DTO y SQL Server (`PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `CHECK`):

| Entidad | Propiedades principales | Relaciones |
| --- | --- | --- |
| **Disciplina** | `Id (int)`, `Nombre (string)`, `Descripcion (string)` | 1:N con `Producto` |
| **Marca** | `Id (int)`, `Nombre (string)`, `Pais (string)` | 1:N con `Producto` |
| **Producto** | `Id (int)`, `Nombre (string)`, `Talla (string)`, `Precio (decimal)`, `Stock (int)`, `EsHomologado (bool)`, `DisciplinaId (int)`, `MarcaId (int)` | N:1 con `Disciplina` y `Marca`; 1:N con `Pedido` |
| **Cliente** | `Id (int)`, `Nombre (string)`, `Email (string, UNIQUE)`, `FechaNacimiento (DateTime)`, `EsCompetidor (bool)` | 1:N con `Pedido` |
| **Pedido** | `Id (int)`, `FechaCompra (DateTime)`, `Total (decimal)`, `Entregado (bool)`, `ClienteId (int)`, `ProductoId (int)` | N:1 con `Cliente` y `Producto` |

---

## 5. Endpoints de la API

Base URL en Docker: `http://localhost:9163` — Documentación Swagger: `http://localhost:9163/swagger`

### Operaciones CRUD (5 entidades)
| Recurso | Métodos y rutas | Códigos HTTP |
| --- | --- | --- |
| **Marcas** | `GET /api/Marcas`, `GET /api/Marcas/{id}`, `POST /api/Marcas`, `PUT /api/Marcas/{id}`, `DELETE /api/Marcas/{id}` | `200`, `201`, `204`, `400`, `404`, `409` |
| **Disciplinas** | `GET /api/Disciplinas`, `GET /api/Disciplinas/{id}`, `POST /api/Disciplinas`, `PUT /api/Disciplinas/{id}`, `DELETE /api/Disciplinas/{id}` | `200`, `201`, `204`, `400`, `404`, `409` |
| **Productos** | `GET /api/Productos`, `GET /api/Productos/{id}`, `POST /api/Productos`, `PUT /api/Productos/{id}`, `DELETE /api/Productos/{id}` | `200`, `201`, `204`, `400`, `404`, `409` |
| **Clientes** | `GET /api/Clientes`, `GET /api/Clientes/{id}`, `POST /api/Clientes`, `PUT /api/Clientes/{id}`, `DELETE /api/Clientes/{id}` | `200`, `201`, `204`, `400`, `404`, `409` |
| **Pedidos** | `GET /api/Pedidos`, `GET /api/Pedidos/{id}`, `POST /api/Pedidos`, `PUT /api/Pedidos/{id}`, `DELETE /api/Pedidos/{id}` | `200`, `201`, `204`, `400`, `404` |

### Recursos relacionados
| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/Disciplinas/{id}/productos` | Lista los productos pertenecientes a una disciplina (`404` si la disciplina no existe) |
| `GET` | `/api/Marcas/{id}/productos` | Lista los productos de una marca (`404` si la marca no existe) |
| `GET` | `/api/Clientes/{id}/pedidos` | Lista los pedidos realizados por un cliente (`404` si el cliente no existe) |

### Búsquedas, filtros y ordenaciones
- **`GET /api/Productos`**
  - `buscar`: búsqueda parcial por nombre (`LIKE`).
  - `talla`: filtro exacto por talla (ej. `M`, `L`, `A2`, `14oz`).
  - `esHomologado`: filtro booleano (`true` / `false`).
  - `ordenarPor`: `nombre` o `precio` (por defecto `id`).
  - `orden`: `asc` o `desc`.
  - *Ejemplo:* `GET /api/Productos?buscar=Guant&ordenarPor=precio&orden=desc`
- **`GET /api/Pedidos`**
  - `entregado`: filtro booleano (`true` / `false`).
  - `ordenarPor`: `fecha` o `total` (por defecto `id`).
  - `orden`: `asc` o `desc`.
  - *Ejemplo:* `GET /api/Pedidos?entregado=false&ordenarPor=total&orden=desc`

### Estadísticas agregadas
| Método | Ruta | Información devuelta |
| --- | --- | --- |
| `GET` | `/api/Estadisticas/ventas` | Total de pedidos, entregados, pendientes, ingresos totales, ticket medio, pedido máximo y mínimo |
| `GET` | `/api/Estadisticas/productos-por-disciplina` | Recuento de productos, stock total y precio promedio, máximo y mínimo agrupados por disciplina |

---

## 6. Instrucciones de ejecución

### Puertos configurados (usuario San Valero)
- **API REST:** puerto anfitrión **`9163`** (`9163:8080`)
- **SQL Server:** puerto anfitrión **`3619`** (`3619:1433`, cifras en orden inverso)

### Ejecución completa con Docker Compose (recomendada)

**Requisitos previos:** tener **Docker Desktop** instalado y en ejecución.

1. Clonar el repositorio y entrar en la carpeta del proyecto (o descomprimir el archivo ZIP de entrega):
   ```powershell
   git clone https://github.com/DavidOrtego/WARMAT-API.git
   cd WARMAT-API
   ```
2. Descargar la imagen de la API desde Docker Hub *(opcional, ya que `docker compose up -d` también la descarga automáticamente si no está en local)*:
   ```powershell
   docker pull davidortego/warmat-api:1.0
   ```
3. Levantar los servicios con Docker Compose (arranca SQL Server, inicializa `WarmatDB` con las 5 tablas y datos semilla, y levanta la API):
   ```powershell
   docker compose up -d
   ```
4. Comprobar que los contenedores están levantados y sanos:
   ```powershell
   docker compose ps
   ```
5. Abrir **Swagger UI** en el navegador:
   - http://localhost:9163/swagger
6. *(Opcional)* Conectarse a SQL Server desde VS Code (extensión **SQL Server / mssql**):
   - **Server:** `localhost` | **Port:** `3619` | **User:** `sa` | **Password:** `Warmat2026!` | **Trust Server Certificate:** `True` | **Database:** `WarmatDB`
7. Para detener los contenedores (manteniendo los datos del volumen):
   ```powershell
   docker compose down
   ```
   *(Para borrar también el volumen de datos y empezar desde cero: `docker compose down -v`)*

### Reconstrucción y publicación de la imagen en Docker Hub
```powershell
docker build -t davidortego/warmat-api:1.0 .
docker login
docker push davidortego/warmat-api:1.0
```

---

## 7. Pruebas con Postman

El proyecto incluye la colección [Postman/Warmat-API.postman_collection.json](Postman/Warmat-API.postman_collection.json) con **9 carpetas y 41 peticiones HTTP** documentadas y con scripts de test (`pm.test`).

1. Levantar la aplicación con `docker compose up -d`.
2. En **Postman**, pulsar **Import** y seleccionar `Postman/Warmat-API.postman_collection.json`.
3. Verificar que la variable de colección `baseUrl` apunta a `http://localhost:9163`.
4. Ejecutar toda la colección desde `...` → **Run collection** (los `POST` guardan dinámicamente los IDs creados para que `PUT` y `DELETE` prueben y limpien sus propios registros).

---

## 8. Metodología Git y Gitflow

El desarrollo se ha gestionado siguiendo **Gitflow** con ramas protegidas de integración y producción, commits atómicos y Pull Requests en GitHub:

- `main`: versión estable de entrega (`v1.0.0`).
- `develop`: rama de integración continua.
- `feature/*`: una rama por funcionalidad (`feature/modelos-datos`, `feature/configuracion-sqlserver`, `feature/crud-marcas`, `feature/crud-disciplinas`, `feature/crud-productos`, `feature/crud-clientes`, `feature/crud-pedidos`, `feature/manejo-errores`, `feature/relaciones-filtros`, `feature/estadisticas`, `feature/docker`, `feature/postman`).
- `release/v1.0.0`: preparación de documentación y cierre hacia `main` y `develop`.

---

## 9. Uso crítico y reflexivo de la IA

Durante el desarrollo se ha utilizado la IA como herramienta de apoyo para consultar dudas y mejorar la calidad del proyecto, revisando y entendiendo cada cambio aplicado:

- **Revisión de fallos y resolución de errores:** se ha utilizado para localizar errores de compilación, nombres de parámetros SQL, validaciones o problemas de conexión con Docker, pidiendo la explicación de cada fallo para poder corregirlo y comprenderlo.
- **Organización del proyecto y Gitflow:** sirvió de apoyo para mantener el repositorio ordenado, separar correctamente el código en capas (`Controllers`, `Service`, `Repositories`, `DTOs`, `Middleware`) y organizar el trabajo en ramas `feature/*`, commits atómicos y Pull Requests.
- **Simplificación con criterio propio:** se ajustaron varias propuestas para evitar complejidad innecesaria y mantener la API clara y manejable (por ejemplo, dejando solo los filtros y ordenaciones necesarios en `Productos` y `Pedidos`).
- **Apoyo en Docker y pruebas:** ayudó a configurar el `Dockerfile`, el `docker-compose.yml` con inicialización automática de la base de datos y la resolución del salto de `IDENTITY` (+1000) en SQL Server, verificando finalmente todo el funcionamiento en Swagger y Postman.
