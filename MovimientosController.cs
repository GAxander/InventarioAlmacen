using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioAlmacen.Data;
using InventarioAlmacen.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventarioAlmacen.Controllers
{
    public class MovimientosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovimientosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Movimientos/Create
        public IActionResult Create()
        {
            ViewBag.Productos = _context.Productos.OrderBy(p => p.Descripcion).ToList();
            ViewData["TipoMovimientos"] = new SelectList(
                new List<string> { "Ingreso", "Transferencia", "Devolucion", "Merma", "Produccion" }
            );
            return View();
        }

        // POST: Movimientos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Codigo,TipoMovimiento,Cantidad,NumeroDocumento,Observacion,FechaMovimiento")] Movimiento movimiento)
        {
            if (ModelState.IsValid)
            {
                if (movimiento.FechaMovimiento == default(DateTime))
                    movimiento.FechaMovimiento = DateTime.Today;

                try
                {
                    var producto = await _context.Productos.FindAsync(movimiento.Codigo);
                    if (producto != null)
                    {
                        // Guardamos stocks antes
                        movimiento.StockAlmacenAntes = producto.StockAlmacen;
                        movimiento.StockProduccionAntes = producto.StockProduccion;

                        // Ajustar stock
                        AjustarStock(producto, movimiento, false);

                        // Guardamos stocks después
                        movimiento.StockAlmacenDespues = producto.StockAlmacen;
                        movimiento.StockProduccionDespues = producto.StockProduccion;

                        _context.Update(producto);
                        _context.Movimientos.Add(movimiento);

                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error al guardar: {ex.Message}");
                }
            }

            ViewBag.Productos = _context.Productos.OrderBy(p => p.Descripcion).ToList();
            ViewData["TipoMovimientos"] = new SelectList(
                new List<string> { "Ingreso", "Transferencia", "Devolucion", "Merma", "Produccion" }, movimiento.TipoMovimiento
            );
            return View(movimiento);
        }

        // GET: Movimientos
        public async Task<IActionResult> Index(
            string? codigo,
            string? nombre,
            string? tipoMovimiento,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            string? numeroDocumento)
        {
            var movimientos = _context.Movimientos
                .Include(m => m.Producto)
                .AsQueryable();

            // Filtros
            if (!string.IsNullOrEmpty(codigo))
                movimientos = movimientos.Where(m => m.Codigo == codigo);

            if (!string.IsNullOrEmpty(nombre))
                movimientos = movimientos.Where(m => m.Producto.Descripcion.Contains(nombre));

            if (!string.IsNullOrEmpty(tipoMovimiento))
                movimientos = movimientos.Where(m => m.TipoMovimiento == tipoMovimiento);

            if (fechaDesde.HasValue)
                movimientos = movimientos.Where(m => m.FechaMovimiento >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                movimientos = movimientos.Where(m => m.FechaMovimiento <= fechaHasta.Value);

            if (!string.IsNullOrEmpty(numeroDocumento))
                movimientos = movimientos.Where(m => m.NumeroDocumento.Contains(numeroDocumento));

            var lista = await movimientos
                .OrderBy(m => m.FechaMovimiento)
                .ToListAsync();

            ViewData["TipoMovimientos"] = new SelectList(
                new List<string> { "Ingreso", "Transferencia", "Devolucion", "Merma", "Produccion" }
            );

            return View(lista);
        }

        // GET: Movimientos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movimiento = await _context.Movimientos.FindAsync(id);
            if (movimiento == null) return NotFound();

            ViewBag.Codigo = new SelectList(_context.Productos, "Codigo", "Descripcion", movimiento.Codigo);
            ViewBag.TipoMovimientos = new SelectList(new List<string>
            {
                "Ingreso", "Transferencia", "Devolucion", "Merma", "Produccion"
            }, movimiento.TipoMovimiento);

            return View(movimiento);
        }

        // POST: Movimientos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movimiento movimiento)
        {
            if (id != movimiento.MovimientoId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var movimientoOriginal = await _context.Movimientos
                        .AsNoTracking()
                        .FirstOrDefaultAsync(m => m.MovimientoId == id);

                    if (movimientoOriginal == null) return NotFound();

                    var productoOriginal = await _context.Productos.FirstOrDefaultAsync(p => p.Codigo == movimientoOriginal.Codigo);
                    var productoNuevo = await _context.Productos.FirstOrDefaultAsync(p => p.Codigo == movimiento.Codigo);

                    if (productoOriginal == null || productoNuevo == null) return NotFound();

                    // Revertir original
                    AjustarStock(productoOriginal, movimientoOriginal, true);

                    // Guardamos stocks antes
                    movimiento.StockAlmacenAntes = productoNuevo.StockAlmacen;
                    movimiento.StockProduccionAntes = productoNuevo.StockProduccion;

                    // Aplicar nuevo
                    AjustarStock(productoNuevo, movimiento, false);

                    // Guardamos stocks después
                    movimiento.StockAlmacenDespues = productoNuevo.StockAlmacen;
                    movimiento.StockProduccionDespues = productoNuevo.StockProduccion;

                    _context.Update(productoOriginal);
                    _context.Update(productoNuevo);
                    _context.Update(movimiento);

                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovimientoExists(movimiento.MovimientoId)) return NotFound();
                    else throw;
                }
            }
            return View(movimiento);
        }

        // GET: Movimientos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movimiento = await _context.Movimientos
                .Include(m => m.Producto)
                .FirstOrDefaultAsync(m => m.MovimientoId == id);

            if (movimiento == null) return NotFound();

            return View(movimiento);
        }

        // POST: Movimientos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movimiento = await _context.Movimientos.FindAsync(id);

            if (movimiento != null)
            {
                var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Codigo == movimiento.Codigo);

                if (producto != null)
                {
                    AjustarStock(producto, movimiento, true);
                    _context.Update(producto);
                }

                _context.Movimientos.Remove(movimiento);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private void AjustarStock(Producto producto, Movimiento movimiento, bool revertir)
        {
            var factor = revertir ? -1 : 1;
            var tipo = (movimiento.TipoMovimiento ?? "").Trim().ToUpperInvariant();

            switch (tipo)
            {
                case "INGRESO":
                    producto.StockAlmacen += factor * movimiento.Cantidad;
                    break;

                case "TRANSFERENCIA":
                    producto.StockAlmacen -= factor * movimiento.Cantidad;
                    producto.StockProduccion += factor * movimiento.Cantidad;
                    break;

                case "DEVOLUCION":
                    producto.StockProduccion -= factor * movimiento.Cantidad;
                    producto.StockAlmacen += factor * movimiento.Cantidad;
                    break;

                case "MERMA":
                case "PRODUCCION":
                    producto.StockProduccion -= factor * movimiento.Cantidad;
                    break;
            }
        }

        private bool MovimientoExists(int id)
        {
            return _context.Movimientos.Any(e => e.MovimientoId == id);
        }

        // --- CreateMultiple ---
        public IActionResult CreateMultiple(int cantidad = 1)
        {
            if (cantidad < 1) cantidad = 1;

            var movimientos = new List<Movimiento>();
            for (int i = 0; i < cantidad; i++)
            {
                movimientos.Add(new Movimiento { FechaMovimiento = DateTime.Now });
            }

            ViewBag.Cantidad = cantidad;
            ViewBag.Productos = _context.Productos.OrderBy(p => p.Descripcion).ToList();
            ViewData["TipoMovimientos"] = new SelectList(
                new List<string> { "Ingreso", "Transferencia", "Devolucion", "Merma", "Produccion" }
            );

            return View(movimientos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMultiple(List<Movimiento> movimientos)
        {
            if (movimientos == null || !movimientos.Any())
            {
                ModelState.AddModelError("", "Debe ingresar al menos un movimiento.");
                ViewBag.Productos = _context.Productos.OrderBy(p => p.Descripcion).ToList();
                return View(new List<Movimiento> { new Movimiento { FechaMovimiento = DateTime.Now } });
            }

            foreach (var mov in movimientos)
            {
                if (string.IsNullOrWhiteSpace(mov.Codigo)) continue;

                var producto = await _context.Productos.FindAsync(mov.Codigo);
                if (producto != null)
                {
                    // Stocks antes
                    mov.StockAlmacenAntes = producto.StockAlmacen;
                    mov.StockProduccionAntes = producto.StockProduccion;

                    AjustarStock(producto, mov, false);

                    // Stocks después
                    mov.StockAlmacenDespues = producto.StockAlmacen;
                    mov.StockProduccionDespues = producto.StockProduccion;

                    _context.Update(producto);
                    _context.Movimientos.Add(mov);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
