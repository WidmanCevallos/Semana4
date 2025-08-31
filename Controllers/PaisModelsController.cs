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
    public class PaisModelsController : Controller
    {
        private readonly DatosDbContext _context;

        public PaisModelsController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: PaisModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.Paises.ToListAsync());
        }

        // GET: PaisModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paisModel = await _context.Paises
                .FirstOrDefaultAsync(m => m.PaisId == id);
            if (paisModel == null)
            {
                return NotFound();
            }

            return View(paisModel);
        }

        // GET: PaisModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PaisModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PaisId,Nombre")] PaisModel paisModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(paisModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(paisModel);
        }

        // GET: PaisModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paisModel = await _context.Paises.FindAsync(id);
            if (paisModel == null)
            {
                return NotFound();
            }
            return View(paisModel);
        }

        // POST: PaisModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PaisId,Nombre")] PaisModel paisModel)
        {
            if (id != paisModel.PaisId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paisModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaisModelExists(paisModel.PaisId))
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
            return View(paisModel);
        }

        // GET: PaisModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paisModel = await _context.Paises
                .FirstOrDefaultAsync(m => m.PaisId == id);
            if (paisModel == null)
            {
                return NotFound();
            }

            return View(paisModel);
        }

        // POST: PaisModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paisModel = await _context.Paises.FindAsync(id);
            if (paisModel != null)
            {
                _context.Paises.Remove(paisModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaisModelExists(int id)
        {
            return _context.Paises.Any(e => e.PaisId == id);
        }
    }
}
