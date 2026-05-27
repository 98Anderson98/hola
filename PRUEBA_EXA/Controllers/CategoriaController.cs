using Microsoft.AspNetCore.Mvc;
using PRUEBA_EXA.Datos;
using PRUEBA_EXA.Models;

namespace PRUEBA_EXA.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CategoriaController(ApplicationDbContext db)
        {
            _db = db;
        }

        // --- LISTAR ---
        public IActionResult Index()
        {
            IEnumerable<Categoria> lista = _db.Categoria;
            return View(lista);
        }

        // --- CREAR (Muestra la vista) ---
        public IActionResult Crear()
        {
            return View();
        }

        // --- CREAR (Guarda en BD) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Categoria categoria)
        {
            // AQUI SE EDITA: Si quieres agregar validaciones extra antes de guardar
            if (ModelState.IsValid)
            {
                _db.Categoria.Add(categoria);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(categoria);
        }

        // --- EDITAR (Muestra la vista con los datos) ---
        public IActionResult Editar(int? id)
        {
            if (id == null || id == 0) return NotFound();
            var obj = _db.Categoria.Find(id);
            if (obj == null) return NotFound();
            return View(obj);
        }

        // --- EDITAR (Guarda los cambios) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Categoria categoria)
        {
            // AQUI SE EDITA: Puedes modificar el objeto 'categoria' antes de guardarlo
            if (ModelState.IsValid)
            {
                _db.Categoria.Update(categoria);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(categoria);
        }

        // --- ELIMINAR (Muestra la confirmación) ---
        public IActionResult Eliminar(int? id)
        {
            if (id == null || id == 0) return NotFound();
            var obj = _db.Categoria.Find(id);
            if (obj == null) return NotFound();
            return View(obj);
        }

        // --- ELIMINAR (Procesa el borrado) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(Categoria categoria)
        {
            // AQUI SE EDITA: Puedes agregar lógica para verificar si está siendo usado antes de borrar
            var obj = _db.Categoria.Find(categoria.Id);
            if (obj == null) return NotFound();

            _db.Categoria.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}