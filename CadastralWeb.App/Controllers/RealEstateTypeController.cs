using CadastralWeb.App.ViewModels;
using CadastralWeb.Domain.Data;
using CadastralWeb.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadastralWeb.App.Controllers
{
    [Authorize(Roles = "Admin")] // Доступ только для Админа
    public class RealEstateTypeController : Controller
    {
        private readonly CadastralDbContext _context;

        public RealEstateTypeController(CadastralDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var types = await _context.RealEstateTypes.ToListAsync();

            var viewModels = types.Select(t => new RealEstateTypeViewModel
            {
                Id = t.Id,
                Name = t.Name,
                PageTitle = "Типы недвижимости"
            }).ToList();

            return View(viewModels);
        }

        public IActionResult Create()
        {
            return View(new RealEstateTypeViewModel { PageTitle = "Создание типа" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RealEstateTypeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var type = new RealEstateType
                {
                    Name = model.Name
                };
                _context.RealEstateTypes.Add(type);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var type = await _context.RealEstateTypes.FindAsync(id);
            if (type == null) return NotFound();

            var model = new RealEstateTypeViewModel
            {
                Id = type.Id,
                Name = type.Name,
                PageTitle = $"Редактирование: {type.Name}"
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RealEstateTypeViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var type = await _context.RealEstateTypes.FindAsync(id);
                    if (type == null) return NotFound();

                    type.Name = model.Name;
                    _context.Update(type);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RealEstateTypeExists(model.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var type = await _context.RealEstateTypes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (type == null) return NotFound();

            var model = new RealEstateTypeViewModel
            {
                Id = type.Id,
                Name = type.Name,
                PageTitle = "Удаление типа"
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var type = await _context.RealEstateTypes.FindAsync(id);
            if (type != null)
            {
                _context.RealEstateTypes.Remove(type);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool RealEstateTypeExists(int id)
        {
            return _context.RealEstateTypes.Any(e => e.Id == id);
        }
    }
}