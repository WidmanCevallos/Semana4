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
    public class EspecieModelsController : Controller
    {
        private readonly DatosDbContext _context;

        public EspecieModelsController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: EspecieModels
        public async Task<IActionResult> Index()
        {
            var datosDbContext = _context.Especies.Include(e => e.Familia);
            return View(await datosDbContext.ToListAsync());
        }

        // GET: EspecieModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var especieModel = await _context.Especies
                .Include(e => e.Familia)
                .FirstOrDefaultAsync(m => m.EspecieId == id);
            if (especieModel == null)
            {
                return NotFound();
            }

            return View(especieModel);
        }

        // GET: EspecieModels/Create
        public IActionResult Create()
        {
            ViewData["FamiliaId"] = new SelectList(_context.Familias, "FamiliaId", "Nombre");
            return View();
        }

        // POST: EspecieModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EspecieId,NombreVulgar,NombreCientifico,FamiliaId,EnPeligroExtincion")] EspecieModel especieModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(especieModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["FamiliaId"] = new SelectList(_context.Familias, "FamiliaId", "Nombre", especieModel.FamiliaId);

            return View(especieModel);
        }

        // GET: EspecieModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var especieModel = await _context.Especies.FindAsync(id);
            if (especieModel == null)
            {
                return NotFound();
            }
            ViewData["FamiliaId"] = new SelectList(_context.Familias, "FamiliaId", "Nombre", especieModel.FamiliaId);
            return View(especieModel);
        }

        // POST: EspecieModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EspecieId,NombreVulgar,NombreCientifico,FamiliaId,EnPeligroExtincion")] EspecieModel especieModel)
        {
            if (id != especieModel.EspecieId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(especieModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EspecieModelExists(especieModel.EspecieId))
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
            ViewData["FamiliaId"] = new SelectList(_context.Familias, "FamiliaId", "Nombre", especieModel.FamiliaId);
            return View(especieModel);
        }

        // GET: EspecieModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var especieModel = await _context.Especies
                .Include(e => e.Familia)
                .FirstOrDefaultAsync(m => m.EspecieId == id);
            if (especieModel == null)
            {
                return NotFound();
            }

            return View(especieModel);
        }

        // POST: EspecieModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var especieModel = await _context.Especies.FindAsync(id);
            if (especieModel != null)
            {
                _context.Especies.Remove(especieModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EspecieModelExists(int id)
        {
            return _context.Especies.Any(e => e.EspecieId == id);
        }
    }
}
