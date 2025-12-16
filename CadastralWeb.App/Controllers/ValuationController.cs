using CadastralWeb.App.ViewModels;
using CadastralWeb.Domain.Data;
using CadastralWeb.Domain.Entities;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions; // Добавлено для Regex

namespace CadastralWeb.App.Controllers
{
    [Authorize]
    public class ValuationController : Controller
    {
        private readonly CadastralDbContext _context;

        public ValuationController(CadastralDbContext context)
        {
            _context = context;
        }

        // === ВСПОМОГАТЕЛЬНЫЙ МЕТОД НОРМАЛИЗАЦИИ (САМОЕ ВАЖНОЕ) ===
        private string NormalizeCadastral(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            // 1. Убираем пробелы по краям
            var s = input.Trim();

            // 2. Убираем ВСЕ виды пробелов внутри (обычные, неразрывные \u00A0, нулевой ширины \u200B)
            s = Regex.Replace(s, @"[\s\u00A0\u200B]+", "");

            // 3. Приводим к нижнему регистру
            return s.ToLowerInvariant();
        }

        public async Task<IActionResult> Index(string searchString, DateTime? dateFrom, DateTime? dateTo)
        {
            var query = _context.Valuations
                .Include(v => v.RealEstateObject)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(v => v.RealEstateObject.Address.Contains(searchString) ||
                                         v.RealEstateObject.CadastralNumber.Contains(searchString));
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(v => v.ValuationDate >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(v => v.ValuationDate <= dateTo.Value);
            }

            var valuations = await query.OrderByDescending(v => v.ValuationDate).ToListAsync();

            var viewModels = valuations.Select(v => new ValuationViewModel
            {
                Id = v.Id,
                ObjectId = v.ObjectId,
                RealEstateObjectAddress = v.RealEstateObject?.Address,
                ValuationDate = v.ValuationDate,
                CadastralValue = v.CadastralValue,
                ValuationMethod = v.ValuationMethod,
                PageTitle = "Реестр оценок"
            }).ToList();

            ViewBag.CurrentFilter = searchString;
            ViewBag.DateFrom = dateFrom?.ToString("yyyy-MM-dd");
            ViewBag.DateTo = dateTo?.ToString("yyyy-MM-dd");

            return View(viewModels);
        }

        public async Task<IActionResult> ExportToExcel()
        {
            var data = await _context.Valuations
                .Include(v => v.RealEstateObject)
                .OrderByDescending(v => v.ValuationDate)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Оценки");
                var currentRow = 1;

                worksheet.Cell(currentRow, 1).Value = "Дата оценки";
                worksheet.Cell(currentRow, 2).Value = "Кадастровая стоимость";
                worksheet.Cell(currentRow, 3).Value = "Метод оценки";
                worksheet.Cell(currentRow, 4).Value = "Объект недвижимости";
                worksheet.Cell(currentRow, 5).Value = "Кадастровый номер";

                var headerRange = worksheet.Range(currentRow, 1, currentRow, 5);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#e8f5e9");
                headerRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                foreach (var item in data)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.ValuationDate;
                    worksheet.Cell(currentRow, 2).Value = item.CadastralValue;
                    worksheet.Cell(currentRow, 2).Style.NumberFormat.Format = "#,##0.00 ₽";
                    worksheet.Cell(currentRow, 3).Value = item.ValuationMethod;
                    worksheet.Cell(currentRow, 4).Value = item.RealEstateObject?.Address;
                    worksheet.Cell(currentRow, 5).Value = item.RealEstateObject?.CadastralNumber;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Valuations_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }

        [HttpGet]
        public IActionResult Import()
        {
            ViewData["Title"] = "Импорт оценок";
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
                TempData["Error"] = "Неверный формат файла. Требуется .xlsx";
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
                            TempData["Error"] = "Файл пуст или не содержит данных.";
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
                        int idxDate = FindColumnIndex(new[] { "дата" });
                        int idxValue = FindColumnIndex(new[] { "стоимость", "цена", "руб" });
                        int idxMethod = FindColumnIndex(new[] { "метод", "подход" });
                        int idxCadastral = FindColumnIndex(new[] { "кадастр", "объект" });

                        // Fallback (стандартный порядок из ExportToExcel)
                        if (idxDate == -1) idxDate = 1;
                        if (idxValue == -1) idxValue = 2;
                        if (idxMethod == -1) idxMethod = 3;
                        if (idxCadastral == -1) idxCadastral = 5; // В твоем примере это была 5 колонка, в моих файлах 4. Код найдет сам.

                        var dataRows = rowsUsed.Skip(1);

                        // === ИСПРАВЛЕНО: Загружаем данные и строим словарь с НОРМАЛИЗОВАННЫМИ ключами ===
                        var dbObjects = await _context.RealEstateObjects
                             .Select(x => new { x.Id, x.CadastralNumber })
                             .AsNoTracking() // Ускорение
                             .ToListAsync();

                        var realEstateObjectsMap = new Dictionary<string, int>();

                        foreach (var obj in dbObjects)
                        {
                            var cleanKey = NormalizeCadastral(obj.CadastralNumber);
                            if (!string.IsNullOrEmpty(cleanKey) && !realEstateObjectsMap.ContainsKey(cleanKey))
                            {
                                realEstateObjectsMap[cleanKey] = obj.Id;
                            }
                        }
                        // ==============================================================================

                        var newValuations = new List<Valuation>();
                        int skippedCount = 0;

                        foreach (var row in dataRows)
                        {
                            // === ИСПРАВЛЕНО: Нормализуем то, что пришло из Excel ===
                            var rawCadastral = row.Cell(idxCadastral).GetValue<string>();
                            var cleanCadastralExcel = NormalizeCadastral(rawCadastral);

                            var method = row.Cell(idxMethod).GetValue<string>();

                            DateTime valDate = DateTime.Today;
                            if (!row.Cell(idxDate).IsEmpty())
                            {
                                if (row.Cell(idxDate).TryGetValue(out DateTime d)) valDate = d;
                            }

                            decimal valValue = 0;
                            row.Cell(idxValue).TryGetValue(out valValue);

                            if (string.IsNullOrWhiteSpace(cleanCadastralExcel) || valValue <= 0)
                            {
                                skippedCount++;
                                continue;
                            }

                            // === ИСПРАВЛЕНО: Ищем по нормализованному ключу ===
                            if (!realEstateObjectsMap.TryGetValue(cleanCadastralExcel, out int objectId))
                            {
                                // Если объект не найден - пропускаем
                                skippedCount++;
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(method)) method = "Не указан";

                            var val = new Valuation
                            {
                                ObjectId = objectId,
                                ValuationDate = valDate,
                                CadastralValue = valValue,
                                ValuationMethod = method
                            };
                            newValuations.Add(val);
                        }

                        if (newValuations.Any())
                        {
                            _context.Valuations.AddRange(newValuations);
                            await _context.SaveChangesAsync();
                            TempData["Success"] = $"Успешно импортировано оценок: {newValuations.Count}. Пропущено строк: {skippedCount} (не найден объект или неверные данные).";
                        }
                        else
                        {
                            TempData["Error"] = $"Ни одной записи не было импортировано. Проверьте кадастровые номера. Пропущено строк: {skippedCount}.";
                        }
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Ошибка при обработке файла: {ex.Message}");
                TempData["Error"] = $"Критическая ошибка: {ex.Message}";
                return View();
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var valuation = await _context.Valuations
                .Include(v => v.RealEstateObject)
                .Include(v => v.ParameterLinks).ThenInclude(p => p.ValuationParameter)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (valuation == null) return NotFound();

            var model = new ValuationViewModel
            {
                Id = valuation.Id,
                ObjectId = valuation.ObjectId,
                RealEstateObjectAddress = valuation.RealEstateObject?.Address,
                ValuationDate = valuation.ValuationDate,
                CadastralValue = valuation.CadastralValue,
                ValuationMethod = valuation.ValuationMethod,
                PageTitle = $"Оценка №{valuation.Id}"
            };

            ViewBag.Parameters = valuation.ParameterLinks;

            return View(model);
        }

        public async Task<IActionResult> Create(int? objectId)
        {
            var model = new ValuationViewModel
            {
                PageTitle = "Новая оценка",
                ValuationDate = DateTime.Today
            };

            if (objectId.HasValue)
            {
                model.ObjectId = objectId.Value;
            }

            await PopulateObjectDropDown(model.ObjectId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ValuationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var valuation = new Valuation
                {
                    ObjectId = model.ObjectId,
                    ValuationDate = model.ValuationDate,
                    CadastralValue = model.CadastralValue,
                    ValuationMethod = model.ValuationMethod
                };

                _context.Valuations.Add(valuation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Оценка успешно создана";
                return RedirectToAction(nameof(Index));
            }
            await PopulateObjectDropDown(model.ObjectId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var valuation = await _context.Valuations.FindAsync(id);
            if (valuation == null) return NotFound();

            var model = new ValuationViewModel
            {
                Id = valuation.Id,
                ObjectId = valuation.ObjectId,
                ValuationDate = valuation.ValuationDate,
                CadastralValue = valuation.CadastralValue,
                ValuationMethod = valuation.ValuationMethod,
                PageTitle = $"Редактирование оценки №{valuation.Id}"
            };

            await PopulateObjectDropDown(valuation.ObjectId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ValuationViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var valuation = await _context.Valuations.FindAsync(id);
                    if (valuation == null) return NotFound();

                    valuation.ObjectId = model.ObjectId;
                    valuation.ValuationDate = model.ValuationDate;
                    valuation.CadastralValue = model.CadastralValue;
                    valuation.ValuationMethod = model.ValuationMethod;

                    _context.Update(valuation);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Изменения сохранены";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ValuationExists(model.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await PopulateObjectDropDown(model.ObjectId);
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var valuation = await _context.Valuations
                .Include(v => v.RealEstateObject)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (valuation == null) return NotFound();

            var model = new ValuationViewModel
            {
                Id = valuation.Id,
                RealEstateObjectAddress = valuation.RealEstateObject?.Address,
                ValuationDate = valuation.ValuationDate,
                CadastralValue = valuation.CadastralValue,
                PageTitle = "Удаление оценки"
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var valuation = await _context.Valuations.FindAsync(id);
            if (valuation != null)
            {
                _context.Valuations.Remove(valuation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Запись об оценке удалена";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ValuationExists(int id)
        {
            return _context.Valuations.Any(e => e.Id == id);
        }

        private async Task PopulateObjectDropDown(int? selectedObjectId = null)
        {
            ViewBag.Objects = new SelectList(await _context.RealEstateObjects
                .OrderBy(r => r.Address)
                .Select(r => new { r.Id, DisplayText = $"{r.CadastralNumber} - {r.Address}" })
                .ToListAsync(), "Id", "DisplayText", selectedObjectId);
        }
    }
}