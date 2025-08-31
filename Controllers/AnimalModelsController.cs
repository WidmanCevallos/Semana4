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
    public class AnimalModelsController : Controller
    {
        private readonly DatosDbContext _context;

        public AnimalModelsController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: AnimalModels
        public async Task<IActionResult> Index()
        {
            var datosDbContext = _context.Animales.Include(a => a.Continente).Include(a => a.Especie).Include(a => a.PaisOrigen).Include(a => a.Zoologico);
            return View(await datosDbContext.ToListAsync());
        }

        // GET: AnimalModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animalModel = await _context.Animales
                .Include(a => a.Continente)
                .Include(a => a.Especie)
                .Include(a => a.PaisOrigen)
                .Include(a => a.Zoologico)
                .FirstOrDefaultAsync(m => m.AnimalId == id);
            if (animalModel == null)
            {
                return NotFound();
            }

            return View(animalModel);
        }

        // GET: AnimalModels/Create
        public IActionResult Create()
        {
            ViewData["ContinenteId"] = new SelectList(_context.Continentes, "ContinenteId", "Nombre");
            ViewData["EspecieId"] = new SelectList(_context.Especies, "EspecieId", "NombreCientifico");
            ViewData["PaisId"] = new SelectList(_context.Paises, "PaisId", "Nombre");
            ViewData["ZooId"] = new SelectList(_context.Zoologicos, "ZooId", "Ciudad");
            return View();
        }

        // POST: AnimalModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AnimalId,EspecieId,Sexo,AnioNacimiento,PaisId,ContinenteId,ZooId")] AnimalModel animalModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(animalModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ContinenteId"] = new SelectList(_context.Continentes, "ContinenteId", "Nombre", animalModel.ContinenteId);
            ViewData["EspecieId"] = new SelectList(_context.Especies, "EspecieId", "NombreCientifico", animalModel.EspecieId);
            ViewData["PaisId"] = new SelectList(_context.Paises, "PaisId", "Nombre", animalModel.PaisId);
            ViewData["ZooId"] = new SelectList(_context.Zoologicos, "ZooId", "Ciudad", animalModel.ZooId);
            return View(animalModel);
        }

        // GET: AnimalModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animalModel = await _context.Animales.FindAsync(id);
            if (animalModel == null)
            {
                return NotFound();
            }
            ViewData["ContinenteId"] = new SelectList(_context.Continentes, "ContinenteId", "Nombre", animalModel.ContinenteId);
            ViewData["EspecieId"] = new SelectList(_context.Especies, "EspecieId", "NombreCientifico", animalModel.EspecieId);
            ViewData["PaisId"] = new SelectList(_context.Paises, "PaisId", "Nombre", animalModel.PaisId);
            ViewData["ZooId"] = new SelectList(_context.Zoologicos, "ZooId", "Ciudad", animalModel.ZooId);
            return View(animalModel);
        }

        // POST: AnimalModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AnimalId,EspecieId,Sexo,AnioNacimiento,PaisId,ContinenteId,ZooId")] AnimalModel animalModel)
        {
            if (id != animalModel.AnimalId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(animalModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnimalModelExists(animalModel.AnimalId))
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
            ViewData["ContinenteId"] = new SelectList(_context.Continentes, "ContinenteId", "Nombre", animalModel.ContinenteId);
            ViewData["EspecieId"] = new SelectList(_context.Especies, "EspecieId", "NombreCientifico", animalModel.EspecieId);
            ViewData["PaisId"] = new SelectList(_context.Paises, "PaisId", "Nombre", animalModel.PaisId);
            ViewData["ZooId"] = new SelectList(_context.Zoologicos, "ZooId", "Ciudad", animalModel.ZooId);
            return View(animalModel);
        }

        // GET: AnimalModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animalModel = await _context.Animales
                .Include(a => a.Continente)
                .Include(a => a.Especie)
                .Include(a => a.PaisOrigen)
                .Include(a => a.Zoologico)
                .FirstOrDefaultAsync(m => m.AnimalId == id);
            if (animalModel == null)
            {
                return NotFound();
            }

            return View(animalModel);
        }

        // POST: AnimalModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animalModel = await _context.Animales.FindAsync(id);
            if (animalModel != null)
            {
                _context.Animales.Remove(animalModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AnimalModelExists(int id)
        {
            return _context.Animales.Any(e => e.AnimalId == id);
        }
    }
}
