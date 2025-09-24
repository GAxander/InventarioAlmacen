using InventarioAlmacen.Models;
using InventarioEmbotelladora.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace InventarioEmbotelladora.Controllers
{
    public class ProduccionesController : Controller
    {
        private readonly InventarioContext _context;

        public ProduccionesController(InventarioContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Producciones.Include(p => p.DetallesProduccion).ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Produccion produccion)
        {
            if (ModelState.IsValid)
            {
                _context.Producciones.Add(produccion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(produccion);
        }
    }
}
