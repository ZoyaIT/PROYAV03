#  Aplicación de Lista de la Compra

## 1. Contexto Elegido y Justificación

**Contexto:** Lista de la compra (Shopping List)

**Justificación:** He elegido este contexto porque es una aplicación práctica y cotidiana que todos utilizamos. Permite demostrar perfectamente las operaciones CRUD mientras se añaden funcionalidades útiles como el seguimiento de cantidades, categorización de productos, y la capacidad de marcar items como comprados. Además, es fácil de entender y visualizar, lo que facilita la evaluación de las funcionalidades implementadas.

## 2. Estructura de la Base de Datos

**Nombre de la tabla:** Productos

| Columna    | Tipo     | Restricciones                    | Descripción                          |
|------------|----------|----------------------------------|--------------------------------------|
| Id         | INTEGER  | PRIMARY KEY AUTOINCREMENT        | Identificador único del producto     |
| Nombre     | TEXT     | NOT NULL                         | Nombre del producto                  |
| Cantidad   | INTEGER  | NOT NULL DEFAULT 1               | Cantidad a comprar                   |
| Categoria  | TEXT     | NOT NULL DEFAULT 'General'       | Categoría del producto               |
| Comprado   | INTEGER  | NOT NULL DEFAULT 0               | Estado (0=pendiente, 1=comprado)    |

**Diagrama de relaciones:** Es una tabla única sin relaciones externas, diseñada específicamente para el almacenamiento de productos de la lista de compra.

## 3. URLs de la Aplicación

- **Lista principal (con filtros):** `/Productos/Index?filtro=todos` - Muestra todos los productos
- **Productos pendientes:** `/Productos/Index?filtro=pendientes` - Filtra productos no comprados
- **Productos comprados:** `/Productos/Index?filtro=comprados` - Filtra productos ya comprados
- **Crear producto:** `/Productos/Crear` - Formulario para añadir nuevo producto
- **Editar producto:** `/Productos/Editar/{id}` - Modificar producto existente
- **Ver detalle:** `/Productos/Detalle/{id}` - Vista detallada del producto
- **Marcar como comprado:** `/Productos/Comprar/{id}` - Cambia el estado a comprado
- **Eliminar producto:** `/Productos/Eliminar/{id}` - Elimina el producto de la lista

## 4. Cambios Realizados respecto al Código Base

### Modelo (Entidad)
- **Cambio de contexto:** De `Tarea` a `Producto`
- **Campo extra añadido:** `Cantidad` (int) y `Categoria` (string)
- **Cambio de nombre de propiedades:** `Titulo` → `Nombre`, `Completada` → `Comprado`

### Base de Datos
- **Nueva tabla:** `Productos` en lugar de `Tareas`
- **Nueva columna:** `Cantidad` y `Categoria`
- **Archivo de BD:** Cambiado de `tareas.db` a `compras.db`

### Controlador
- **Renombrado:** `TareasController` → `ProductosController`
- **Añadida funcionalidad de edición:** Métodos `Editar` (GET y POST)
- **Añadida funcionalidad de detalle:** Método `Detalle` (GET)
- **Añadido sistema de filtrado:** Parámetro `filtro` en Index
- **Validación mejorada:** Comprobación de nombre (mínimo 3 caracteres) y cantidad (>0)
- **Mensajes de error:** Implementado `ModelState.AddModelError` para mostrar errores en el formulario

### Vistas
- **Index:** Añadidos botones de filtro, muestra cantidad y categoría, botón de detalle
- **Crear:** Validación con mensajes de error, selector de categorías
- **Editar:** Nueva vista con formulario pre-rellenado
- **Detalle:** Nueva vista para mostrar información completa
- **CSS:** Diseño moderno con gradientes, efectos hover, y diseño responsive

### Funcionalidades Extra
- **Filtrado** (Parte 3 opcional): Implementado filtro por estado (todos/pendientes/comprados)
- **Detalle** (Parte 3 opcional): Vista individual con toda la información del producto

## 5. Capturas de Pantalla

### Vista Principal (Index)
![Vista principal con lista de productos]
*Muestra todos los productos con sus cantidades, categorías y botones de acción*

### Formulario de Creación
![Formulario para añadir producto]
*Incluye validación y selector de categorías*

### Vista de Edición
![Formulario de edición con datos pre-rellenados]
*Permite modificar producto existente*

### Vista de Detalle
![Página de detalle del producto]
*Muestra toda la información del producto de forma estructurada*

### Filtrado por Estado
![Productos pendientes filtrados]
*Filtro que muestra solo productos no comprados*

### Validación de Errores
![Mensajes de error en formulario]
*Muestra errores cuando el nombre es demasiado corto o la cantidad es inválida*

**Nota:** Todas las capturas de pantalla se encuentran en una carpeta llamada "Capturas ".

---
## Tecnologías Utilizadas
- ASP.NET Core MVC
- SQLite
- HTML5/CSS3
- C# 

## Instalación y Ejecución
1. Clonar el repositorio
2. Ejecutar `dotnet restore`
3. Ejecutar `dotnet run`
4. Navegar a `http://localhost:5000`