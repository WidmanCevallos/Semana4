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
    public class FamiliaModelsController : Controller
    {
        private readonly DatosDbContext _context;

        public FamiliaModelsController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: FamiliaModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.Familias.ToListAsync());
        }

        // GET: FamiliaModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var familiaModel = await _context.Familias
                .FirstOrDefaultAsync(m => m.FamiliaId == id);
            if (familiaModel == null)
            {
                return NotFound();
            }

            return View(familiaModel);
        }

        // GET: FamiliaModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FamiliaModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FamiliaId,Nombre")] FamiliaModel familiaModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(familiaModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(familiaModel);
        }

        // GET: FamiliaModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var familiaModel = await _context.Familias.FindAsync(id);
            if (familiaModel == null)
            {
                return NotFound();
            }
            return View(familiaModel);
        }

        // POST: FamiliaModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FamiliaId,Nombre")] FamiliaModel familiaModel)
        {
            if (id != familiaModel.FamiliaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(familiaModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FamiliaModelExists(familiaModel.FamiliaId))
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
            return View(familiaModel);
        }

        // GET: FamiliaModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var familiaModel = await _context.Familias
                .FirstOrDefaultAsync(m => m.FamiliaId == id);
            if (familiaModel == null)
            {
                return NotFound();
            }

            return View(familiaModel);
        }

        // POST: FamiliaModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var familiaModel = await _context.Familias.FindAsync(id);
            if (familiaModel != null)
            {
                _context.Familias.Remove(familiaModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FamiliaModelExists(int id)
        {
            return _context.Familias.Any(e => e.FamiliaId == id);
        }
    }
}
