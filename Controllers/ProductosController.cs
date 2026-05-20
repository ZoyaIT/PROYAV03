using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using TodoMVC.Data;
using TodoMVC.Models;

namespace TodoMVC.Controllers;

public class ProductosController : Controller
{
    // GET: Productos
    public IActionResult Index(string filtro = "todos")
    {
        var productos = new List<Producto>();
        
        using var conexion = Database.AbrirConexion();
        string sql;
        
        // Apply filter based on parameter
        if (filtro == "pendientes")
            sql = "SELECT Id, Nombre, Cantidad, Categoria, Comprado FROM Productos WHERE Comprado = 0 ORDER BY Id DESC";
        else if (filtro == "comprados")
            sql = "SELECT Id, Nombre, Cantidad, Categoria, Comprado FROM Productos WHERE Comprado = 1 ORDER BY Id DESC";
        else
            sql = "SELECT Id, Nombre, Cantidad, Categoria, Comprado FROM Productos ORDER BY Id DESC";
        
        using var comando = new SqliteCommand(sql, conexion);
        using var reader = comando.ExecuteReader();

        while (reader.Read())
        {
            productos.Add(new Producto
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Cantidad = reader.GetInt32(2),
                Categoria = reader.GetString(3),
                Comprado = reader.GetInt32(4) == 1
            });
        }

        ViewBag.FiltroActual = filtro;
        return View(productos);
    }

    // GET: Productos/Crear
    public IActionResult Crear()
    {
        return View();
    }

    // POST: Productos/Crear
    [HttpPost]
    public IActionResult Crear(Producto producto)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(producto.Nombre) || producto.Nombre.Length < 3)
        {
            ModelState.AddModelError("Nombre", "El nombre debe tener al menos 3 caracteres");
            return View(producto);
        }
        
        if (producto.Cantidad <= 0)
        {
            ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0");
            return View(producto);
        }

        using var conexion = Database.AbrirConexion();
        var sql = "INSERT INTO Productos (Nombre, Cantidad, Categoria, Comprado) VALUES (@nombre, @cantidad, @categoria, 0)";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@nombre", producto.Nombre);
        comando.Parameters.AddWithValue("@cantidad", producto.Cantidad);
        comando.Parameters.AddWithValue("@categoria", producto.Categoria ?? "General");
        comando.ExecuteNonQuery();

        return RedirectToAction("Index");
    }

    // GET: Productos/Editar/5
    public IActionResult Editar(int id)
    {
        using var conexion = Database.AbrirConexion();
        var sql = "SELECT Id, Nombre, Cantidad, Categoria, Comprado FROM Productos WHERE Id = @id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);
        
        using var reader = comando.ExecuteReader();
        
        if (reader.Read())
        {
            var producto = new Producto
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Cantidad = reader.GetInt32(2),
                Categoria = reader.GetString(3),
                Comprado = reader.GetInt32(4) == 1
            };
            return View(producto);
        }
        
        return RedirectToAction("Index");
    }

    // POST: Productos/Editar/5
    [HttpPost]
    public IActionResult Editar(Producto producto)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(producto.Nombre) || producto.Nombre.Length < 3)
        {
            ModelState.AddModelError("Nombre", "El nombre debe tener al menos 3 caracteres");
            return View(producto);
        }
        
        if (producto.Cantidad <= 0)
        {
            ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0");
            return View(producto);
        }

        using var conexion = Database.AbrirConexion();
        var sql = "UPDATE Productos SET Nombre = @nombre, Cantidad = @cantidad, Categoria = @categoria WHERE Id = @id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@nombre", producto.Nombre);
        comando.Parameters.AddWithValue("@cantidad", producto.Cantidad);
        comando.Parameters.AddWithValue("@categoria", producto.Categoria ?? "General");
        comando.Parameters.AddWithValue("@id", producto.Id);
        comando.ExecuteNonQuery();

        return RedirectToAction("Index");
    }

    // GET: Productos/Comprar/5
    public IActionResult Comprar(int id)
    {
        using var conexion = Database.AbrirConexion();
        var sql = "UPDATE Productos SET Comprado = 1 WHERE Id = @id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);
        comando.ExecuteNonQuery();

        return RedirectToAction("Index");
    }

    // GET: Productos/Detalle/5 (Extra feature)
    public IActionResult Detalle(int id)
    {
        using var conexion = Database.AbrirConexion();
        var sql = "SELECT Id, Nombre, Cantidad, Categoria, Comprado FROM Productos WHERE Id = @id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);
        
        using var reader = comando.ExecuteReader();
        
        if (reader.Read())
        {
            var producto = new Producto
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Cantidad = reader.GetInt32(2),
                Categoria = reader.GetString(3),
                Comprado = reader.GetInt32(4) == 1
            };
            return View(producto);
        }
        
        return RedirectToAction("Index");
    }

    // GET: Productos/Eliminar/5
    public IActionResult Eliminar(int id)
    {
        using var conexion = Database.AbrirConexion();
        var sql = "DELETE FROM Productos WHERE Id = @id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);
        comando.ExecuteNonQuery();

        return RedirectToAction("Index");
    }
}