using CadastralWeb.App.ViewModels;
using CadastralWeb.Domain.Data;
using CadastralWeb.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadastralWeb.App.Controllers
{
    [Authorize(Roles = "Admin")] // Доступ только для Админа
    public class ValuationParameterController : Controller
    {
        private readonly CadastralDbContext _context;

        public ValuationParameterController(CadastralDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var parameters = await _context.ValuationParameters.ToListAsync();
            var viewModels = parameters.Select(p => new ValuationParameterViewModel
            {
                Id = p.Id,
                Name = p.Name,
                DataType = p.DataType,
                PageTitle = "Параметры оценки"
            }).ToList();

            return View(viewModels);
        }

        public IActionResult Create()
        {
            return View(new ValuationParameterViewModel { PageTitle = "Создание параметра" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ValuationParameterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var parameter = new ValuationParameter
                {
                    Name = model.Name,
                    DataType = model.DataType
                };
                _context.ValuationParameters.Add(parameter);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var parameter = await _context.ValuationParameters.FindAsync(id);
            if (parameter == null) return NotFound();

            var model = new ValuationParameterViewModel
            {
                Id = parameter.Id,
                Name = parameter.Name,
                DataType = parameter.DataType,
                PageTitle = $"Редактирование: {parameter.Name}"
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ValuationParameterViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var parameter = await _context.ValuationParameters.FindAsync(id);
                    if (parameter == null) return NotFound();

                    parameter.Name = model.Name;
                    parameter.DataType = model.DataType;

                    _context.Update(parameter);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ValuationParameterExists(model.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var parameter = await _context.ValuationParameters
                .FirstOrDefaultAsync(m => m.Id == id);
            if (parameter == null) return NotFound();

            var model = new ValuationParameterViewModel
            {
                Id = parameter.Id,
                Name = parameter.Name,
                DataType = parameter.DataType,
                PageTitle = "Удаление параметра"
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var parameter = await _context.ValuationParameters.FindAsync(id);
            if (parameter != null)
            {
                _context.ValuationParameters.Remove(parameter);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ValuationParameterExists(int id)
        {
            return _context.Valuations.Any(e => e.Id == id);
        }
    }
}