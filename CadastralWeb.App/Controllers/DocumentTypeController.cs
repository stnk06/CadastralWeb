using CadastralWeb.App.ViewModels;
using CadastralWeb.Domain.Data;
using CadastralWeb.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadastralWeb.App.Controllers
{
    [Authorize(Roles = "Admin")] // Доступ только для Админа
    public class DocumentTypeController : Controller
    {
        private readonly CadastralDbContext _context;

        public DocumentTypeController(CadastralDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var types = await _context.DocumentTypes.ToListAsync();
            var viewModels = types.Select(t => new DocumentTypeViewModel
            {
                Id = t.Id,
                Name = t.Name,
                PageTitle = "Типы документов"
            }).ToList();

            return View(viewModels);
        }

        public IActionResult Create()
        {
            return View(new DocumentTypeViewModel { PageTitle = "Создание типа документа" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DocumentTypeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var type = new DocumentType
                {
                    Name = model.Name
                };
                _context.DocumentTypes.Add(type);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var type = await _context.DocumentTypes.FindAsync(id);
            if (type == null) return NotFound();

            var model = new DocumentTypeViewModel
            {
                Id = type.Id,
                Name = type.Name,
                PageTitle = $"Редактирование: {type.Name}"
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DocumentTypeViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var type = await _context.DocumentTypes.FindAsync(id);
                    if (type == null) return NotFound();

                    type.Name = model.Name;
                    _context.Update(type);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentTypeExists(model.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var type = await _context.DocumentTypes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (type == null) return NotFound();

            var model = new DocumentTypeViewModel
            {
                Id = type.Id,
                Name = type.Name,
                PageTitle = "Удаление типа документа"
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var type = await _context.DocumentTypes.FindAsync(id);
            if (type != null)
            {
                _context.DocumentTypes.Remove(type);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DocumentTypeExists(int id)
        {
            return _context.DocumentTypes.Any(e => e.Id == id);
        }
    }
}