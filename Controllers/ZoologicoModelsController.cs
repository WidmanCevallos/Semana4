using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TareaS4.Data;
using TareaS4.Models.Entidades;

namespace TareaS4.Controllers
{
    public class ZoologicoModelsController : Controller
    {
        private readonly DatosDbContext _context;

        public ZoologicoModelsController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: ZoologicoModels
        public async Task<IActionResult> Index()
        {
            var datosDbContext = _context.Zoologicos.Include(z => z.Pais);
            return View(await datosDbContext.ToListAsync());
        }

        // GET: ZoologicoModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zoologicoModel = await _context.Zoologicos
                .Include(z => z.Pais)
                .FirstOrDefaultAsync(m => m.ZooId == id);
            if (zoologicoModel == null)
            {
                return NotFound();
            }

            return View(zoologicoModel);
        }

        // GET: ZoologicoModels/Create
        public IActionResult Create()
        {
            ViewData["PaisId"] = new SelectList(_context.Paises, "PaisId", "Nombre");
            return View();
        }

        // POST: ZoologicoModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ZooId,Nombre,Ciudad,PaisId,Tamano,PresupuestoAnual")] ZoologicoModel zoologicoModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(zoologicoModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PaisId"] = new SelectList(_context.Paises, "PaisId", "Nombre", zoologicoModel.PaisId);
            return View(zoologicoModel);
        }

        // GET: ZoologicoModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zoologicoModel = await _context.Zoologicos.FindAsync(id);
            if (zoologicoModel == null)
            {
                return NotFound();
            }
            ViewData["PaisId"] = new SelectList(_context.Paises, "PaisId", "Nombre", zoologicoModel.PaisId);
            return View(zoologicoModel);
        }

        // POST: ZoologicoModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ZooId,Nombre,Ciudad,PaisId,Tamano,PresupuestoAnual")] ZoologicoModel zoologicoModel)
        {
            if (id != zoologicoModel.ZooId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(zoologicoModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ZoologicoModelExists(zoologicoModel.ZooId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["PaisId"] = new SelectList(_context.Paises, "PaisId", "Nombre", zoologicoModel.PaisId);
            return View(zoologicoModel);
        }

        // GET: ZoologicoModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zoologicoModel = await _context.Zoologicos
                .Include(z => z.Pais)
                .FirstOrDefaultAsync(m => m.ZooId == id);
            if (zoologicoModel == null)
            {
                return NotFound();
            }

            return View(zoologicoModel);
        }

        // POST: ZoologicoModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var zoologicoModel = await _context.Zoologicos.FindAsync(id);
            if (zoologicoModel != null)
            {
                _context.Zoologicos.Remove(zoologicoModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ZoologicoModelExists(int id)
        {
            return _context.Zoologicos.Any(e => e.ZooId == id);
        }
    }
}
