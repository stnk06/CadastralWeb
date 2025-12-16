using CadastralWeb.App.ViewModels;
using CadastralWeb.Domain.Data;
using CadastralWeb.Domain.Entities;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace CadastralWeb.App.Controllers
{
    [Authorize]
    public class DocumentController : Controller
    {
        private readonly CadastralDbContext _context;

        public DocumentController(CadastralDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, int? typeId)
        {
            var query = _context.Documents
                .Include(d => d.RealEstateObject)
                .Include(d => d.DocumentType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(d => d.DocumentNumber.Contains(searchString) ||
                                         d.RealEstateObject.Address.Contains(searchString));
            }

            if (typeId.HasValue)
            {
                query = query.Where(d => d.TypeId == typeId);
            }

            var documents = await query.ToListAsync();

            var viewModels = documents.Select(d => new DocumentViewModel
            {
                Id = d.Id,
                ObjectId = d.ObjectId,
                RealEstateObjectAddress = d.RealEstateObject?.Address,
                TypeId = d.TypeId,
                DocumentTypeName = d.DocumentType?.Name,
                DocumentNumber = d.DocumentNumber,
                IssueDate = d.IssueDate,
                PageTitle = "Реестр документов"
            }).ToList();

            ViewBag.Types = new SelectList(await _context.DocumentTypes.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", typeId);
            ViewBag.CurrentFilter = searchString;

            return View(viewModels);
        }

        public async Task<IActionResult> ExportToExcel()
        {
            var data = await _context.Documents
                .Include(d => d.RealEstateObject)
                .Include(d => d.DocumentType)
                .OrderByDescending(d => d.IssueDate)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Документы");
                var currentRow = 1;

                worksheet.Cell(currentRow, 1).Value = "Номер документа";
                worksheet.Cell(currentRow, 2).Value = "Тип";
                worksheet.Cell(currentRow, 3).Value = "Дата выдачи";
                worksheet.Cell(currentRow, 4).Value = "Объект недвижимости";
                worksheet.Cell(currentRow, 5).Value = "Кадастровый номер объекта";

                var headerRange = worksheet.Range(currentRow, 1, currentRow, 5);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#e8f5e9");
                headerRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                foreach (var item in data)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.DocumentNumber;
                    worksheet.Cell(currentRow, 2).Value = item.DocumentType?.Name;
                    worksheet.Cell(currentRow, 3).Value = item.IssueDate;
                    worksheet.Cell(currentRow, 4).Value = item.RealEstateObject?.Address;
                    worksheet.Cell(currentRow, 5).Value = item.RealEstateObject?.CadastralNumber;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Documents_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }

        [HttpGet]
        public IActionResult Import()
        {
            ViewData["Title"] = "Импорт документов";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Файл не выбран.");
                TempData["Error"] = "Файл не выбран.";
                return View();
            }

            if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "Поддерживаются только файлы формата .xlsx");
                TempData["Error"] = "Неверный формат файла.";
                return View();
            }

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var rowsUsed = worksheet.RangeUsed().RowsUsed().ToList();

                        if (rowsUsed.Count < 2)
                        {
                            ModelState.AddModelError("", "Файл пуст или не содержит данных.");
                            TempData["Error"] = "Файл пуст.";
                            return View();
                        }

                        var headerRow = rowsUsed[0];

                        int FindColumnIndex(string[] keywords)
                        {
                            foreach (var cell in headerRow.CellsUsed())
                            {
                                var cellValue = cell.GetValue<string>().Trim();
                                if (keywords.Any(k => cellValue.Contains(k, StringComparison.OrdinalIgnoreCase)))
                                {
                                    return cell.Address.ColumnNumber;
                                }
                            }
                            return -1;
                        }

                        // Поиск колонок
                        int idxNumber = FindColumnIndex(new[] { "номер документа", "№", "документ" });
                        int idxType = FindColumnIndex(new[] { "тип", "вид" });
                        int idxDate = FindColumnIndex(new[] { "дата", "выдача" });
                        // Ищем кадастровый номер для привязки к объекту
                        int idxCadastral = FindColumnIndex(new[] { "кадастр", "объект" });

                        // Fallback (если заголовки не найдены, используем порядок как при экспорте)
                        if (idxNumber == -1) idxNumber = 1;
                        if (idxType == -1) idxType = 2;
                        if (idxDate == -1) idxDate = 3;
                        if (idxCadastral == -1) idxCadastral = 5;

                        var dataRows = rowsUsed.Skip(1);

                        // Кэшируем данные для ускорения
                        var docTypes = await _context.DocumentTypes.ToDictionaryAsync(t => t.Name, t => t.Id);
                        var realEstateObjects = await _context.RealEstateObjects
                            .ToDictionaryAsync(r => r.CadastralNumber.Trim(), r => r.Id);

                        var newDocuments = new List<Document>();
                        int skipped = 0;

                        foreach (var row in dataRows)
                        {
                            var docNumber = row.Cell(idxNumber).GetValue<string>();
                            var typeName = row.Cell(idxType).GetValue<string>();
                            var cadastralNumber = row.Cell(idxCadastral).GetValue<string>()?.Trim();

                            DateTime issueDate = DateTime.Today;
                            if (!row.Cell(idxDate).IsEmpty())
                            {
                                if (row.Cell(idxDate).TryGetValue(out DateTime d)) issueDate = d;
                            }

                            if (string.IsNullOrWhiteSpace(docNumber) || string.IsNullOrWhiteSpace(cadastralNumber))
                            {
                                skipped++;
                                continue;
                            }

                            // 1. Ищем объект недвижимости
                            if (!realEstateObjects.TryGetValue(cadastralNumber, out int objectId))
                            {
                                // Если объекта нет - пропускаем строку (нельзя создать документ без объекта)
                                skipped++;
                                continue;
                            }

                            // 2. Ищем или создаем тип документа
                            if (string.IsNullOrWhiteSpace(typeName)) typeName = "Прочее";

                            if (!docTypes.TryGetValue(typeName, out int typeId))
                            {
                                var newType = new DocumentType { Name = typeName };
                                _context.DocumentTypes.Add(newType);
                                await _context.SaveChangesAsync();
                                typeId = newType.Id;
                                docTypes[typeName] = typeId;
                            }

                            // 3. Применяем логику префиксов
                            string prefix = typeName.Contains("ЕГРН", StringComparison.OrdinalIgnoreCase) ? "ЕГРН-" : "ДОК-";
                            // Очищаем номер от старых префиксов, если они есть в Excel
                            string cleanNumber = Regex.Replace(docNumber, "^(ЕГРН-|ДОК-)", "", RegexOptions.IgnoreCase);
                            string finalNumber = prefix + cleanNumber;

                            var doc = new Document
                            {
                                ObjectId = objectId,
                                TypeId = typeId,
                                DocumentNumber = finalNumber,
                                IssueDate = issueDate
                            };
                            newDocuments.Add(doc);
                        }

                        if (newDocuments.Any())
                        {
                            _context.Documents.AddRange(newDocuments);
                            await _context.SaveChangesAsync();
                            TempData["Success"] = $"Импортировано документов: {newDocuments.Count}. Пропущено: {skipped}";
                        }
                        else
                        {
                            TempData["Error"] = "Нет данных для импорта.";
                        }
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Ошибка при обработке файла: {ex.Message}");
                TempData["Error"] = $"Ошибка: {ex.Message}";
                return View();
            }
        }

        public async Task<IActionResult> Create(int? objectId)
        {
            var model = new DocumentViewModel
            {
                PageTitle = "Новый документ",
                IssueDate = DateTime.Today
            };

            if (objectId.HasValue)
            {
                model.ObjectId = objectId.Value;
            }

            await PopulateDropDowns(model.ObjectId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DocumentViewModel model)
        {
            if (ModelState.IsValid)
            {
                await ApplyDocumentPrefix(model);

                var document = new Document
                {
                    ObjectId = model.ObjectId,
                    TypeId = model.TypeId,
                    DocumentNumber = model.DocumentNumber,
                    IssueDate = model.IssueDate
                };

                _context.Documents.Add(document);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Документ создан";
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDowns(model.ObjectId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var document = await _context.Documents.FindAsync(id);
            if (document == null) return NotFound();

            var model = new DocumentViewModel
            {
                Id = document.Id,
                ObjectId = document.ObjectId,
                TypeId = document.TypeId,
                DocumentNumber = document.DocumentNumber,
                IssueDate = document.IssueDate,
                PageTitle = $"Редактирование документа №{document.DocumentNumber}"
            };

            await PopulateDropDowns(document.ObjectId, document.TypeId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DocumentViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var document = await _context.Documents.FindAsync(id);
                    if (document == null) return NotFound();

                    await ApplyDocumentPrefix(model);

                    document.ObjectId = model.ObjectId;
                    document.TypeId = model.TypeId;
                    document.DocumentNumber = model.DocumentNumber;
                    document.IssueDate = model.IssueDate;

                    _context.Update(document);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Документ обновлен";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentExists(model.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDowns(model.ObjectId, model.TypeId);
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var document = await _context.Documents
                .Include(d => d.RealEstateObject)
                .Include(d => d.DocumentType)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (document == null) return NotFound();

            var model = new DocumentViewModel
            {
                Id = document.Id,
                DocumentNumber = document.DocumentNumber,
                DocumentTypeName = document.DocumentType?.Name,
                RealEstateObjectAddress = document.RealEstateObject?.Address,
                IssueDate = document.IssueDate,
                PageTitle = "Удаление документа"
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var document = await _context.Documents.FindAsync(id);
            if (document != null)
            {
                _context.Documents.Remove(document);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Документ удален";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task ApplyDocumentPrefix(DocumentViewModel model)
        {
            var docType = await _context.DocumentTypes.FindAsync(model.TypeId);
            if (docType != null)
            {
                string targetPrefix = "ДОК-";

                if (docType.Name.Contains("ЕГРН", StringComparison.OrdinalIgnoreCase))
                {
                    targetPrefix = "ЕГРН-";
                }

                string rawNumber = Regex.Replace(model.DocumentNumber, "^(ЕГРН-|ДОК-)", "", RegexOptions.IgnoreCase);
                model.DocumentNumber = targetPrefix + rawNumber;
            }
        }

        private bool DocumentExists(int id)
        {
            return _context.Documents.Any(e => e.Id == id);
        }

        private async Task PopulateDropDowns(int? selectedObjectId = null, int? selectedTypeId = null)
        {
            ViewBag.Objects = new SelectList(await _context.RealEstateObjects
                .OrderBy(r => r.Address)
                .Select(r => new { r.Id, DisplayText = $"{r.CadastralNumber} - {r.Address}" })
                .ToListAsync(), "Id", "DisplayText", selectedObjectId);

            var types = await _context.DocumentTypes.OrderBy(t => t.Name).ToListAsync();
            ViewBag.Types = new SelectList(types, "Id", "Name", selectedTypeId);

            ViewBag.TypeNames = System.Text.Json.JsonSerializer.Serialize(types.ToDictionary(t => t.Id, t => t.Name));
        }
    }
}