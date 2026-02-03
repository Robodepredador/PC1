using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PC1.Datos;
using PC1.Models;

namespace PC1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Metodo GET : Listar los libros
        public async Task<IActionResult> Index()
        {
            try
            {
                var libros = await _context.Libros
                    .Include(l => l.Autor)
                    .ToListAsync();
                return View(libros);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar los libros");
                TempData["Error"] = "Error al cargar los libros: " + ex.Message;
                return View(new List<Libro>());
            }
        }

        // Metodo GET : Registro
        public async Task<IActionResult> Registrar()
        {
            await CargarAutores();
            return View();
        }

        // Metodo POST: Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(Libro libro)
        {
            try
            {
                ModelState.Remove("Autor");

                if (ModelState.IsValid)
                {
                    _context.Libros.Add(libro);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Libro registrado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        _logger.LogWarning("Error de validación: {Error}", error.ErrorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar el libro");
                TempData["Error"] = "Error al registrar el libro: " + ex.Message;
            }

            await CargarAutores();
            return View(libro);
        }

        // Metodo GET: Editar libros
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "ID no proporcionado";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var libro = await _context.Libros.FindAsync(id);
                if (libro == null)
                {
                    TempData["Error"] = "Libro no encontrado";
                    return RedirectToAction(nameof(Index));
                }

                await CargarAutores();
                return View(libro);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar el libro para editar");
                TempData["Error"] = "Error al cargar el libro: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // Metodo POST: Editar libros
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Libro libro)
        {
            if (id != libro.CodigoLibro)
            {
                TempData["Error"] = "ID no coincide";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                ModelState.Remove("Autor");

                if (ModelState.IsValid)
                {
                    _context.Update(libro);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Libro actualizado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        _logger.LogWarning("Error de validación: {Error}", error.ErrorMessage);
                    }
                }
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Error de concurrencia al actualizar el libro");
                if (!LibroExists(libro.CodigoLibro))
                {
                    TempData["Error"] = "El libro ya no existe";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Error de concurrencia al actualizar";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el libro");
                TempData["Error"] = "Error al actualizar el libro: " + ex.Message;
            }

            await CargarAutores();
            return View(libro);
        }

        // Metodo GET: Eliminar libros
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "ID no proporcionado";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var libro = await _context.Libros.FindAsync(id);
                if (libro == null)
                {
                    TempData["Error"] = "Libro no encontrado";
                    return RedirectToAction(nameof(Index));
                }

                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Libro eliminado exitosamente";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el libro");
                TempData["Error"] = "Error al eliminar el libro: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // Método auxiliar para cargar la lista de autores
        private async Task CargarAutores()
        {
            var autores = await _context.Autores.ToListAsync();
            ViewBag.Autores = new SelectList(autores, "AutorId", "Nombre");
        }

        // Método auxiliar para verificar si existe un libro
        private bool LibroExists(int id)
        {
            return _context.Libros.Any(e => e.CodigoLibro == id);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}