using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventarioAlmacen.Data;
using InventarioAlmacen.Models;

namespace InventarioAlmacen.Controllers
{
    public class DetallesProduccionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DetallesProduccionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DetallesProduccion
        public async Task<IActionResult> Index()
        {
            var detalles = _context.DetallesProduccion
                .Include(d => d.Produccion)
                .Include(d => d.Producto);
            return View(await detalles.ToListAsync());
        }

        // GET: DetallesProduccion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var detalleProduccion = await _context.DetallesProduccion
                .Include(d => d.Produccion)
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(m => m.DetalleProduccionId == id);

            if (detalleProduccion == null) return NotFound();

            return View(detalleProduccion);
        }

        // GET: DetallesProduccion/Create
        public IActionResult Create()
        {
            ViewData["ProduccionId"] = new SelectList(_context.Producciones, "ProduccionId", "ProduccionId");
            ViewData["Codigo"] = new SelectList(_context.Productos, "Codigo", "Descripcion");
            return View();
        }

        // POST: DetallesProduccion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DetalleProduccionId,ProduccionId,Codigo,TipoDetalle,Cantidad")] DetalleProduccion detalleProduccion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detalleProduccion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProduccionId"] = new SelectList(_context.Producciones, "ProduccionId", "ProduccionId", detalleProduccion.ProduccionId);
            ViewData["Codigo"] = new SelectList(_context.Productos, "Codigo", "Descripcion", detalleProduccion.Codigo);
            return View(detalleProduccion);
        }

        // GET: DetallesProduccion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var detalleProduccion = await _context.DetallesProduccion.FindAsync(id);
            if (detalleProduccion == null) return NotFound();

            ViewData["ProduccionId"] = new SelectList(_context.Produccion, "ProduccionId", "ProduccionId", detalleProduccion.ProduccionId);
            ViewData["Codigo"] = new SelectList(_context.Productos, "Codigo", "Descripcion", detalleProduccion.Codigo);
            return View(detalleProduccion);
        }

        // POST: DetallesProduccion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DetalleProduccionId,ProduccionId,Codigo,TipoDetalle,Cantidad")] DetalleProduccion detalleProduccion)
        {
            if (id != detalleProduccion.DetalleProduccionId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleProduccion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleProduccionExists(detalleProduccion.DetalleProduccionId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProduccionId"] = new SelectList(_context.Producciones, "ProduccionId", "ProduccionId", detalleProduccion.ProduccionId);
            ViewData["Codigo"] = new SelectList(_context.Productos, "Codigo", "Descripcion", detalleProduccion.Codigo);
            return View(detalleProduccion);
        }

        // GET: DetallesProduccion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var detalleProduccion = await _context.DetallesProduccion
                .Include(d => d.Produccion)
                .Include(d => d.Producto)
                .FirstOrDefaultAsync(m => m.DetalleProduccionId == id);

            if (detalleProduccion == null) return NotFound();

            return View(detalleProduccion);
        }

        // POST: DetallesProduccion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleProduccion = await _context.DetallesProduccion.FindAsync(id);
            _context.DetallesProduccion.Remove(detalleProduccion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DetalleProduccionExists(int id)
        {
            return _context.DetallesProduccion.Any(e => e.DetalleProduccionId == id);
        }
    }
}
