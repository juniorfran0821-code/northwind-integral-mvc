# Northwind Integral – ASP.NET Core MVC + EF Core (Database First) + PostgreSQL

Aplicación web que administra las 12 tablas de la base de datos Northwind (versión PostgreSQL). Incluye CRUD completo, validaciones, navegación por módulos, diseño con Bootstrap, indicadores de registros con LINQ y ViewBag, y paginación de 5 registros por página.

## Requisitos

| Herramienta | Versión                    |
| ----------- | -------------------------- |
| .NET SDK    | 10.0 o superior            |
| PostgreSQL  | 16 o superior              |
| pgAdmin 4   | Cualquier versión reciente |
| Git         | Cualquier versión reciente |

Comprobar el SDK de .NET:

```bash
dotnet --version
```

## 1. Configurar PostgreSQL

1. Instalar PostgreSQL desde https://www.postgresql.org/download/ con las opciones por defecto.
2. Durante la instalación, definir la contraseña del usuario `postgres` y anotarla.
3. Dejar el puerto por defecto `5432`.
4. Comprobar que el servicio de PostgreSQL esté iniciado en Servicios de Windows y que pgAdmin se pueda conectar al servidor local.

## 2. Restaurar la base de datos

El script está en `database/Northwind_Postgres.sql`. Crea las 12 tablas con sus datos, claves primarias, claves foráneas e índices.

### Opción A: pgAdmin

1. Clic derecho en **Databases** → **Create** → **Database…** → nombre `northwind` → **Save**.
2. Clic derecho en `northwind` → **Query Tool**.
3. Abrir el archivo `database/Northwind_Postgres.sql` con el ícono de carpeta.
4. Ejecutar con **F5**. Debe terminar sin errores.

### Opción B: consola (psql)

Desde la raíz del repositorio:

```bash
psql -U postgres -c "CREATE DATABASE northwind;"
psql -U postgres -d northwind -f database/Northwind_Postgres.sql
```

Si `psql` no se reconoce, usar la ruta completa, por ejemplo `"C:\Program Files\PostgreSQL\18\bin\psql.exe"`.

### Verificación

```sql
SELECT COUNT(*) FROM products;
```

El resultado debe ser `77`.

## 3. Clonar el repositorio

```bash
git clone https://github.com/juniorfran0821-code/northwind-integral-mvc.git
cd northwind-integral-mvc/NorthwindIntegral
```

## 4. Establecer la conexión

El archivo `appsettings.json` solo tiene una contraseña de ejemplo (`YOUR_PASSWORD`). La cadena real se guarda con **User Secrets**, fuera del repositorio, para no publicar la contraseña.

Ejecutar dentro de `NorthwindIntegral`, cambiando `YOUR_PASSWORD` por la contraseña real de `postgres`:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=northwind;Username=postgres;Password=YOUR_PASSWORD"
```

Si PostgreSQL usa otro puerto, otro usuario u otro nombre de base, cambiar esos valores en el mismo comando.

## 5. Ejecutar la aplicación

```bash
dotnet restore
dotnet build
dotnet run
```

Abrir en el navegador la dirección que aparece en la consola, en la línea `Now listening on: https://localhost:xxxx`. La primera vez, si el navegador avisa del certificado de desarrollo, ejecutar `dotnet dev-certs https --trust` y volver a ejecutar la aplicación.

## Módulos

| Menú      | Módulos                                               |
| --------- | ----------------------------------------------------- |
| Catalog   | Products, Categories, Suppliers                       |
| Sales     | Orders, Order Details, Customers, Shippers            |
| Staff     | Employees, Employee Territories, Territories, Regions |
| Reference | US States                                             |

Cada módulo tiene Index (paginado de 5 en 5), Details, Create, Edit y Delete. Las tablas intermedias `order_details` y `employee_territories` usan su llave compuesta real. Si un registro tiene datos relacionados, no se elimina y se muestra un mensaje.

## Estructura del repositorio

```text
northwind-integral-mvc/
├── database/
│   └── Northwind_Postgres.sql
├── NorthwindIntegral/
│   ├── Controllers/
│   ├── Data/            NorthwindContext
│   ├── Models/          Entidades generadas con scaffold
│   ├── Views/
│   ├── wwwroot/
│   ├── Program.cs
│   └── appsettings.json
├── .gitignore
└── README.md
```

## Generación de modelos (referencia)

Los modelos se generaron con este comando:

```bash
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Npgsql.EntityFrameworkCore.PostgreSQL --output-dir Models --context-dir Data --context NorthwindContext --no-onconfiguring --data-annotations --force
```

No es necesario volver a ejecutarlo para usar el proyecto. Si se ejecuta otra vez, se pierden los ajustes manuales, como la entidad `EmployeeTerritory`.

## Problemas comunes

| Error                                 | Solución                                                           |
| ------------------------------------- | ------------------------------------------------------------------ |
| `password authentication failed`      | Revisar la contraseña guardada con `dotnet user-secrets set`.      |
| `database "northwind" does not exist` | Crear la base y ejecutar el script del paso 2.                     |
| `Connection refused`                  | Iniciar el servicio de PostgreSQL y revisar el puerto.             |
| `relation "products" does not exist`  | El script no se ejecutó en la base `northwind`. Repetir el paso 2. |
