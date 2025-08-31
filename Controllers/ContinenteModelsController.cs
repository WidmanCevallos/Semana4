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
    public class ContinenteModelsController : Controller
    {
        private readonly DatosDbContext _context;

        public ContinenteModelsController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: ContinenteModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.Continentes.ToListAsync());
        }

        // GET: ContinenteModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var continenteModel = await _context.Continentes
                .FirstOrDefaultAsync(m => m.ContinenteId == id);
            if (continenteModel == null)
            {
                return NotFound();
            }

            return View(continenteModel);
        }

        // GET: ContinenteModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ContinenteModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContinenteId,Nombre")] ContinenteModel continenteModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(continenteModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(continenteModel);
        }

        // GET: ContinenteModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var continenteModel = await _context.Continentes.FindAsync(id);
            if (continenteModel == null)
            {
                return NotFound();
            }
            return View(continenteModel);
        }

        // POST: ContinenteModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContinenteId,Nombre")] ContinenteModel continenteModel)
        {
            if (id != continenteModel.ContinenteId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(continenteModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContinenteModelExists(continenteModel.ContinenteId))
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
            return View(continenteModel);
        }

        // GET: ContinenteModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var continenteModel = await _context.Continentes
                .FirstOrDefaultAsync(m => m.ContinenteId == id);
            if (continenteModel == null)
            {
                return NotFound();
            }

            return View(continenteModel);
        }

        // POST: ContinenteModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var continenteModel = await _context.Continentes.FindAsync(id);
            if (continenteModel != null)
            {
                _context.Continentes.Remove(continenteModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContinenteModelExists(int id)
        {
            return _context.Continentes.Any(e => e.ContinenteId == id);
        }
    }
}
