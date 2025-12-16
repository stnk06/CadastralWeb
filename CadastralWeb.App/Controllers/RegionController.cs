using CadastralWeb.App.ViewModels;
using CadastralWeb.Domain.Data;
using CadastralWeb.Domain.Entities;
using Microsoft.AspNetCore.Authorization; // Добавлено
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadastralWeb.App.Controllers
{
    // ВЕСЬ контроллер доступен ТОЛЬКО администраторам
    [Authorize(Roles = "Admin")]
    public class RegionController : Controller
    {
        private readonly CadastralDbContext _context;

        public RegionController(CadastralDbContext context)
        {
            _context = context;
        }

        // GET: Region
        public async Task<IActionResult> Index()
        {
            var regions = await _context.Regions.ToListAsync();

            var viewModels = regions.Select(r => new RegionViewModel
            {
                Id = r.Id,
                Name = r.Name,
                Code = r.Code,
                PageTitle = "Список регионов"
            }).ToList();

            return View(viewModels);
        }

        // GET: Region/Create
        public IActionResult Create()
        {
            return View(new RegionViewModel { PageTitle = "Создание региона" });
        }

        // POST: Region/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var region = new Region
                {
                    Name = model.Name,
                    Code = model.Code
                };

                _context.Regions.Add(region);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Region/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var region = await _context.Regions.FindAsync(id);
            if (region == null) return NotFound();

            var model = new RegionViewModel
            {
                Id = region.Id,
                Name = region.Name,
                Code = region.Code,
                PageTitle = $"Редактирование: {region.Name}"
            };

            return View(model);
        }

        // POST: Region/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RegionViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var region = await _context.Regions.FindAsync(id);
                    if (region == null) return NotFound();

                    region.Name = model.Name;
                    region.Code = model.Code;

                    _context.Update(region);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RegionExists(model.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Region/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var region = await _context.Regions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (region == null) return NotFound();

            var model = new RegionViewModel
            {
                Id = region.Id,
                Name = region.Name,
                Code = region.Code,
                PageTitle = "Удаление региона"
            };

            return View(model);
        }

        // POST: Region/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var region = await _context.Regions.FindAsync(id);
            if (region != null)
            {
                _context.Regions.Remove(region);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool RegionExists(int id)
        {
            return _context.Regions.Any(e => e.Id == id);
        }
    }
}