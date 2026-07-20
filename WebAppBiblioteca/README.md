# WebAppBiblioteca - API REST (.NET 8 + MySQL)

Implementación de la Web API "Biblioteca" con las 3 entidades solicitadas: **Autor**, **Categoría** y **Libro**, cada una con las 4 operaciones pedidas: **Crear, Listar, Obtener por Id y Modificar**.

## Qué se agregó sobre tu avance

Ya tenías construido el módulo de **Autor** (Entity, Dto, Parametros, Servicio, Controller) pero solo con `Crear` y `Listar`. Se completó y replicó el mismo patrón para las 3 entidades:

- `ObtenerAutorPorId` y `ModificarAutor` (faltaban en Autor)
- Módulo completo de **Categoría**: `IServicioCategoria`, `ServicioCategoria`, `CategoriaController`
- Módulo completo de **Libro**: `IServicioLibro`, `ServicioLibro`, `LibroController` (con JOIN a Autor y Categoria para traer sus nombres en el listado)
- Registro de los nuevos servicios en `Program.cs`
- Política de CORS abierta (para poder probar con la página `frontend-prueba/index.html`)
- `schema.sql` con el script de tu base de datos + datos de ejemplo
- `frontend-prueba/index.html`: actualicé la página de prueba que subiste (`biblioteca.rar`) porque llamaba a rutas y campos que no coincidían con el backend (ej. `api/Category/CreateCategory` en vez de `api/Categoria/CrearCategoria`, o mandaba `year`/`categoryId` que no existen en tu modelo). Ahora sí refleja los endpoints reales y permite listar y editar.

## Estructura de endpoints (rutas tipo `[action]`)

Todos devuelven un objeto `Respuesta { status, isSucces, statusMessage, value }`.

**Autor** — `api/Author/...`
- GET `ListarAutores`
- GET `ObtenerAutorPorId?id=1`
- POST `CrearAutor` → `{ "nombre": "..." }`
- PUT `ModificarAutor` → `{ "id": 1, "nombre": "..." }`

**Categoría** — `api/Categoria/...`
- GET `ListarCategorias`
- GET `ObtenerCategoriaPorId?id=1`
- POST `CrearCategoria` → `{ "nombre": "..." }`
- PUT `ModificarCategoria` → `{ "id": 1, "nombre": "..." }`

**Libro** — `api/Libro/...`
- GET `ListarLibros`
- GET `ObtenerLibroPorId?id=1`
- POST `CrearLibro` → `{ "titulo": "...", "descripcion": "...", "idAutor": 1, "idCategoria": 1 }`
- PUT `ModificarLibro` → `{ "id": 1, "titulo": "...", "descripcion": "...", "idAutor": 1, "idCategoria": 1 }`

## Cómo correrlo

1. **Base de datos**: ejecuta `schema.sql` en tu servidor MySQL (crea la BD `biblioteca` con las 3 tablas y algunos datos de ejemplo).
2. **Connection string**: en `appsettings.json`, ajusta `ConnectionString.DefaultConnection` con tu usuario/contraseña reales de MySQL:
   ```
   Server=localhost;Port=3306;Database=biblioteca;Uid=root;Pwd=TU_CONTRASEÑA;
   ```
3. Abre `WebAppBiblioteca.sln` en Visual Studio (o `cd WebAppBiblioteca && dotnet restore && dotnet run` desde consola).
4. Con la API corriendo, entra a `/swagger` para probar todos los endpoints desde el navegador.
5. (Opcional) Abre `frontend-prueba/index.html` directamente en el navegador para probar visualmente; ajusta la constante `BASE_URL` del script si tu puerto es distinto (revisa `Properties/launchSettings.json`).

## Nota sobre el patrón de código

Se mantuvo exactamente el mismo estilo que ya usabas: ADO.NET puro con `MySql.Data.MySqlClient` (sin Entity Framework), capas separadas en `Entity/`, `Dto/`, `Parametros/<Entidad>/`, `Servicios/` (interfaz + implementación) y `Controllers/`, y el patrón de respuesta uniforme con la clase `Respuesta`.
