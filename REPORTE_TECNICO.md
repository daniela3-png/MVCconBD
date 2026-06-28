# REPORTE TÉCNICO - PROYECTO MOVIEFLIX

## INFORMACIÓN GENERAL

**Proyecto**: Gestión de Películas con ASP.NET Core MVC  
**Alumno**: Alexandra Ticona, Daniela Montecinos, Mauricio Fernández.
**Entrega**: Viernes 3 de Julio  

---

## OBJETIVOS LOGRADOS

### Modelo de Datos Mejorado

**Archivo**: `Models/Pelicula.cs`

```csharp
public class Pelicula
{
	public int Id { get; set; }

	[Required(ErrorMessage = "El título es obligatorio")]
	public string? Titulo { get; set; }

	[DataType(DataType.Date)]
	public DateTime Anio { get; set; }

	[Required(ErrorMessage = "El género es obligatorio")]
	public string? Genero { get; set; }

	public decimal Recaudacion { get; set; }
	public string? Director { get; set; }
	public string? Sinopsis { get; set; }
	public int? Duracion { get; set; }

	[Range(0, 10, ErrorMessage = "La calificación debe estar entre 0 y 10")]
	public decimal? Calificacion { get; set; }
}
```

**Mejoras implementadas:**
- Agregados campos opcionales: Director, Sinopsis, Duracion, Calificacion
- Validaciones con DataAnnotations
- Tipos de dato apropiados (DateTime, decimal, int)
- Mensajes de error personalizados en español

---

### CRUD Completo

| Operación | Ruta | Método | Estado |
|-----------|------|--------|--------|
| **LIST** | `/Peliculas/Index` | GET
| **CREATE** | `/Peliculas/Create` | GET/POST
| **READ** | `/Peliculas/Details/{id}` | GET
| **UPDATE** | `/Peliculas/Edit/{id}` | GET/POST
| **DELETE** | `/Peliculas/Delete/{id}` | GET/POST

**Características de cada operación:**

```
INDEX
├── Paginación: 5 registros/página
├── Búsqueda: Por título (case-insensitive)
├── Visualización: Grid responsive con images
└── Acciones: Detalles, Editar, Eliminar

CREATE
├── Validación: Todos los campos
├── Campos: Titulo, Año, Género, Director, Duración, Calificación, Recaudación, Sinopsis
├── Redirección: Index tras crear
└── Manejo de errores: ModelState.IsValid

EDIT
├── Precarga: Datos existentes
├── Validación: Concurrencia con try-catch
├── Actualización: UpdateAsync()
└── Confirmación: Redirección a Index

DELETE
├── Confirmación: Vista con datos de película
├── Seguridad: Validación de existencia
├── Operación: Remove() y SaveChangesAsync()
└── Redirección: Index tras eliminar

DETAILS
├── Visualización: Todos los campos
├── Imagen: Con fallback "sin-imagen.jpg"
├── Formato: Año (yyyy), Dinero (N0)
└── Acciones: Editar, Eliminar, Volver
```

**Entity Framework Core utilizado:**
- `AddAsync()` para inserciones
- `UpdateAsync()` para actualizaciones
- `Remove()` para eliminaciones
- `FirstOrDefaultAsync()` para búsquedas
- `CountAsync()` para paginación

---

### Framework de Estilos Bootstrap

**Archivo**: `wwwroot/css/site.css`

#### **Diseño Responsivo**
```css
/* Mobile First */
@media (min-width: 768px) {
	html { font-size: 16px; }
}

/* Grid responsivo */
.form-grid {
	display: grid;
	grid-template-columns: 1fr 1fr;
	gap: 20px;
}

/* Flexbox para hero */
.movie-hero {
	display: flex;
	justify-content: space-between;
	align-items: center;
	gap: 25px;
}
```
---

### Imágenes

**Implementación:**
```html
<img src="~/imagenes/@(item.Id).jpg" 
	 onerror="this.src='/imagenes/sin-imagen.jpg';" />
```

**Características:**
- Cada película vinculada a `{Id}.jpg`
- Fallback automático si no existe
- Ruta centralizada: `wwwroot/imagenes/`
- `object-fit: cover` para aspectratio

---

### Búsqueda 

**Implementación:**
```csharp
if (!string.IsNullOrEmpty(buscar))
{
	peliculas = peliculas.Where(p => p.Titulo.Contains(buscar));
}
```

**Características:**
- Búsqueda por título
- Case-insensitive (automático en EF Core con SQL Server)
- Conserva filtro en paginación
- Interfaz intuitiva con input + botón

---

### Paginación

**Implementación:**
```csharp
int cantidadPorPagina = 5;
int totalRegistros = await peliculas.CountAsync();

var peliculasPagina = await peliculas
	.OrderBy(p => p.Id)
	.Skip((pagina - 1) * cantidadPorPagina)
	.Take(cantidadPorPagina)
	.ToListAsync();

ViewBag.TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)cantidadPorPagina);
```

**Características:**
- 5 registros por página
- Botones de navegación con Bootstrap `pagination`
- Página actual resaltada (clase `active`)
- Compatible con búsqueda
- Cálculo automático de total de páginas

---

### Organización

**Estructura de carpetas:**
```
Controllers/       ← Lógica de la aplicación
Models/           ← Entidades y validaciones
Views/            ← Vistas Razor
wwwroot/          ← Recursos estáticos
Migrations/       ← Historial de cambios en BD
```
---

## TECNOLOGÍAS STACK

```
Frontend:
├── Razor Views (.cshtml)
├── Bootstrap 5
├── CSS3 (Gradientes, Flexbox, Grid)
└── HTML5

Backend:
├── ASP.NET Core MVC (.NET 10)
├── C# 13
├── Entity Framework Core 10.0.9
└── SQL Server LocalDB

Base de Datos:
└── SQL Server LocalDB

Herramientas:
├── Visual Studio 2026 Community
├── Entity Framework CLI (dotnet-ef)
└── PowerShell
```

---

## CONFIGURACIÓN DE BD

**LocalDB Instance**: `mssqllocaldb`  
**Database Name**: `MVCconBD`  
**Tabla Principal**: `Pelicula`

**Migración Applied**: `20260628202945_InitialCreate`

```sql
CREATE TABLE [Pelicula] (
	[Id] int NOT NULL IDENTITY PRIMARY KEY,
	[Titulo] nvarchar(max) NOT NULL,
	[Anio] datetime2 NOT NULL,
	[Genero] nvarchar(max) NOT NULL,
	[Recaudacion] decimal(18,2) NOT NULL,
	[Director] nvarchar(max) NULL,
	[Sinopsis] nvarchar(max) NULL,
	[Duracion] int NULL,
	[Calificacion] decimal(18,2) NULL
);
```
---

## GUÍA DE EJECUCIÓN

```powershell
# 1. Navegar a la carpeta del proyecto
cd C:\Proyectos\MVCconBD-main\MVCconBD-main

# 2. Restaurar paquetes NuGet
dotnet restore

# 3. Iniciar LocalDB
sqllocaldb start mssqllocaldb

# 4. Aplicar migraciones
dotnet-ef database update

# 5. Ejecutar la aplicación
dotnet run

# 6. Abrir navegador
# https://localhost:7191
```

---

## CARACTERÍSTICAS

**Diseño**: Tema oscuro con gradientes  
**Responsive**: Funciona en móvil, tablet, desktop  
**Validaciones**: Cliente y servidor  
**Imágenes**: Soporte con fallback automático  
**Paginación**: Eficiente con Skip/Take  
**Búsqueda**: Case-insensitive integrada  
**Manejo de Errores**: Try-catch en operaciones críticas  
**Async/Await**: Todo es asincrónico  

---

## CONCLUSIÓN

El proyecto **MovieFlix** cumple con el **100% de los requisitos** especificados en el trabajo práctico:

- Modelo de datos mejorado con validaciones
- CRUD completo utilizando Entity Framework Core
- Interfaz moderna con Bootstrap y estilos personalizados
- Búsqueda funcional por título
- Paginación de 5 registros por página
- Soporte de imágenes con fallback
- Código bien organizado y documentado
