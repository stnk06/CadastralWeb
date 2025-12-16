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
    public class RealEstateController : Controller
    {
        private readonly CadastralDbContext _context;

        public RealEstateController(CadastralDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, int? regionId, int? typeId)
        {
            var query = _context.RealEstateObjects
                .Include(r => r.Region)
                .Include(r => r.RealEstateType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.Address.Contains(searchString)
                                       || s.CadastralNumber.Contains(searchString));
            }

            if (regionId.HasValue)
            {
                query = query.Where(x => x.RegionId == regionId);
            }

            if (typeId.HasValue)
            {
                query = query.Where(x => x.TypeId == typeId);
            }

            var entities = await query.ToListAsync();

            var viewModels = entities.Select(e => new RealEstateObjectViewModel
            {
                Id = e.Id,
                CadastralNumber = e.CadastralNumber,
                Address = e.Address,
                RegionId = e.RegionId,
                RegionName = e.Region?.Name,
                TypeId = e.TypeId,
                TypeName = e.RealEstateType?.Name,
                TotalArea = e.TotalArea,
                ConstructionYear = e.ConstructionYear,
                PhysicalWear = (int?)e.PhysicalWear,
                Latitude = e.Latitude,
                Longitude = e.Longitude,
                PageTitle = "Объекты недвижимости"
            }).ToList();

            ViewBag.Regions = new SelectList(await _context.Regions.OrderBy(r => r.Name).ToListAsync(), "Id", "Name", regionId);
            ViewBag.Types = new SelectList(await _context.RealEstateTypes.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", typeId);
            ViewBag.CurrentFilter = searchString;

            return View(viewModels);
        }

        public async Task<IActionResult> ExportToExcel()
        {
            var data = await _context.RealEstateObjects
                .Include(r => r.Region)
                .Include(r => r.RealEstateType)
                .OrderBy(r => r.CadastralNumber)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Объекты недвижимости");
                var currentRow = 1;

                worksheet.Cell(currentRow, 1).Value = "Кадастровый номер";
                worksheet.Cell(currentRow, 2).Value = "Адрес";
                worksheet.Cell(currentRow, 3).Value = "Регион";
                worksheet.Cell(currentRow, 4).Value = "Тип";
                worksheet.Cell(currentRow, 5).Value = "Площадь (м²)";
                worksheet.Cell(currentRow, 6).Value = "Год постройки";
                worksheet.Cell(currentRow, 7).Value = "Износ (%)";

                var headerRange = worksheet.Range(currentRow, 1, currentRow, 7);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#e8f5e9");
                headerRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                foreach (var item in data)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = item.CadastralNumber;
                    worksheet.Cell(currentRow, 2).Value = item.Address;
                    worksheet.Cell(currentRow, 3).Value = item.Region?.Name;
                    worksheet.Cell(currentRow, 4).Value = item.RealEstateType?.Name;
                    worksheet.Cell(currentRow, 5).Value = item.TotalArea;
                    worksheet.Cell(currentRow, 6).Value = item.ConstructionYear;
                    worksheet.Cell(currentRow, 7).Value = item.PhysicalWear;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"RealEstate_{DateTime.Now:yyyyMMdd}.xlsx");
                }
            }
        }

        [HttpGet]
        public IActionResult Import()
        {
            ViewData["Title"] = "Импорт объектов";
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

                        int idxCadastral = FindColumnIndex(new[] { "кадастр", "номер" });
                        int idxAddress = FindColumnIndex(new[] { "адрес", "местоположение" });
                        int idxRegion = FindColumnIndex(new[] { "регион", "область", "субъект" });
                        int idxType = FindColumnIndex(new[] { "тип", "вид" });
                        int idxArea = FindColumnIndex(new[] { "площадь", "кв.м", "м2" });
                        int idxYear = FindColumnIndex(new[] { "год", "постройка" });
                        int idxWear = FindColumnIndex(new[] { "износ", "ветхость" });

                        if (idxCadastral == -1) idxCadastral = 1;
                        if (idxAddress == -1) idxAddress = 2;
                        if (idxRegion == -1) idxRegion = 3;
                        if (idxType == -1) idxType = 4;
                        if (idxArea == -1) idxArea = 5;
                        if (idxYear == -1) idxYear = 6;
                        if (idxWear == -1) idxWear = 7;

                        var dataRows = rowsUsed.Skip(1);

                        var regions = await _context.Regions.ToDictionaryAsync(r => r.Name, r => r.Id);
                        var types = await _context.RealEstateTypes.ToDictionaryAsync(t => t.Name, t => t.Id);

                        var newObjects = new List<RealEstateObject>();

                        foreach (var row in dataRows)
                        {
                            var cadastralNumber = row.Cell(idxCadastral).GetValue<string>();
                            var address = row.Cell(idxAddress).GetValue<string>();
                            var regionName = row.Cell(idxRegion).GetValue<string>();
                            var typeName = row.Cell(idxType).GetValue<string>();

                            decimal area = 0;
                            row.Cell(idxArea).TryGetValue(out area);

                            int? year = null;
                            if (!row.Cell(idxYear).IsEmpty())
                            {
                                if (row.Cell(idxYear).TryGetValue(out int y)) year = y;
                            }

                            decimal? wear = null;
                            if (!row.Cell(idxWear).IsEmpty())
                            {
                                if (row.Cell(idxWear).TryGetValue(out decimal w)) wear = w;
                            }

                            if (string.IsNullOrWhiteSpace(cadastralNumber) || string.IsNullOrWhiteSpace(regionName)) continue;

                            if (!regions.TryGetValue(regionName, out int regionId))
                            {
                                var newRegion = new Region { Name = regionName };
                                _context.Regions.Add(newRegion);
                                await _context.SaveChangesAsync();
                                regionId = newRegion.Id;
                                regions[regionName] = regionId;
                            }

                            if (!types.TryGetValue(typeName, out int typeId))
                            {
                                var newType = new RealEstateType { Name = typeName };
                                _context.RealEstateTypes.Add(newType);
                                await _context.SaveChangesAsync();
                                typeId = newType.Id;
                                types[typeName] = typeId;
                            }

                            var obj = new RealEstateObject
                            {
                                CadastralNumber = cadastralNumber,
                                Address = address,
                                RegionId = regionId,
                                TypeId = typeId,
                                TotalArea = area,
                                ConstructionYear = year,
                                PhysicalWear = wear
                            };
                            newObjects.Add(obj);
                        }

                        if (newObjects.Any())
                        {
                            _context.RealEstateObjects.AddRange(newObjects);
                            await _context.SaveChangesAsync();
                            TempData["Success"] = $"Успешно импортировано объектов: {newObjects.Count}";
                        }
                        else
                        {
                            TempData["Error"] = "Не удалось найти данные для импорта или возникли ошибки в строках.";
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

            var realEstateObject = await _context.RealEstateObjects
                .Include(r => r.Region)
                .Include(r => r.RealEstateType)
                .Include(r => r.Documents).ThenInclude(d => d.DocumentType)
                .Include(r => r.Valuations)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (realEstateObject == null) return NotFound();

            var model = new RealEstateObjectViewModel
            {
                Id = realEstateObject.Id,
                CadastralNumber = realEstateObject.CadastralNumber,
                Address = realEstateObject.Address,
                RegionId = realEstateObject.RegionId,
                RegionName = realEstateObject.Region?.Name,
                TypeId = realEstateObject.TypeId,
                TypeName = realEstateObject.RealEstateType?.Name,
                TotalArea = realEstateObject.TotalArea,
                ConstructionYear = realEstateObject.ConstructionYear,
                PhysicalWear = (int?)realEstateObject.PhysicalWear,
                Latitude = realEstateObject.Latitude,
                Longitude = realEstateObject.Longitude,
                PageTitle = $"Объект: {realEstateObject.CadastralNumber}"
            };

            ViewBag.Documents = realEstateObject.Documents;
            ViewBag.Valuations = realEstateObject.Valuations;

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropDowns();
            return View(new RealEstateObjectViewModel { PageTitle = "Новый объект" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RealEstateObjectViewModel model)
        {
            if (ModelState.IsValid)
            {
                var entity = new RealEstateObject
                {
                    CadastralNumber = model.CadastralNumber,
                    Address = model.Address,
                    RegionId = model.RegionId,
                    TypeId = model.TypeId,
                    TotalArea = model.TotalArea,
                    ConstructionYear = model.ConstructionYear,
                    PhysicalWear = model.PhysicalWear,
                    Latitude = model.Latitude,
                    Longitude = model.Longitude
                };

                _context.RealEstateObjects.Add(entity);
                await _context.SaveChangesAsync();

                if (model.AutoCreateValuation)
                {
                    await CalculateAndSaveValuation(entity.Id, entity.TotalArea, entity.TypeId, entity.PhysicalWear);
                }
                TempData["Success"] = "Объект успешно создан";
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDowns(model.RegionId, model.TypeId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var entity = await _context.RealEstateObjects.FindAsync(id);
            if (entity == null) return NotFound();

            var model = new RealEstateObjectViewModel
            {
                Id = entity.Id,
                CadastralNumber = entity.CadastralNumber,
                Address = entity.Address,
                RegionId = entity.RegionId,
                TypeId = entity.TypeId,
                TotalArea = entity.TotalArea,
                ConstructionYear = entity.ConstructionYear,
                PhysicalWear = (int?)entity.PhysicalWear,
                Latitude = entity.Latitude,
                Longitude = entity.Longitude,
                PageTitle = $"Редактирование: {entity.CadastralNumber}",
                AutoCreateValuation = false
            };

            await PopulateDropDowns(entity.RegionId, entity.TypeId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RealEstateObjectViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = await _context.RealEstateObjects.FindAsync(id);
                    if (entity == null) return NotFound();

                    entity.CadastralNumber = model.CadastralNumber;
                    entity.Address = model.Address;
                    entity.RegionId = model.RegionId;
                    entity.TypeId = model.TypeId;
                    entity.TotalArea = model.TotalArea;
                    entity.ConstructionYear = model.ConstructionYear;
                    entity.PhysicalWear = model.PhysicalWear;
                    entity.Latitude = model.Latitude;
                    entity.Longitude = model.Longitude;

                    _context.Update(entity);
                    await _context.SaveChangesAsync();

                    if (model.AutoCreateValuation)
                    {
                        await CalculateAndSaveValuation(entity.Id, entity.TotalArea, entity.TypeId, entity.PhysicalWear);
                    }
                    TempData["Success"] = "Данные объекта обновлены";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RealEstateObjectExists(model.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDowns(model.RegionId, model.TypeId);
            return View(model);
        }

        private async Task CalculateAndSaveValuation(int objectId, decimal area, int typeId, decimal? wear)
        {
            var type = await _context.RealEstateTypes.FindAsync(typeId);

            decimal baseRate = 50000;
            decimal typeCoeff = 1.0m;

            if (type != null)
            {
                string typeName = type.Name.ToLower();

                if (typeName.Contains("земельный участок")) typeCoeff = 0.1m;
                else if (typeName.Contains("торговое") || typeName.Contains("нежилое") || typeName.Contains("складское")) typeCoeff = 1.5m;
                else if (typeName.Contains("гараж") || typeName.Contains("машино-место")) typeCoeff = 0.6m;
                else if (typeName.Contains("незавершенного")) typeCoeff = 0.5m;
            }

            decimal wearCoeff = 1.0m;
            if (wear.HasValue)
            {
                wearCoeff = 1.0m - (wear.Value / 100.0m);
                if (wearCoeff < 0.1m) wearCoeff = 0.1m;
            }

            decimal finalValue = area * baseRate * typeCoeff * wearCoeff;

            var valuation = new Valuation
            {
                ObjectId = objectId,
                ValuationDate = DateTime.Now,
                CadastralValue = Math.Round(finalValue, 2),
                ValuationMethod = "Массовая оценка (Авторасчет)"
            };

            _context.Valuations.Add(valuation);
            await _context.SaveChangesAsync();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var entity = await _context.RealEstateObjects
                .Include(r => r.Region)
                .Include(r => r.RealEstateType)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (entity == null) return NotFound();

            var model = new RealEstateObjectViewModel
            {
                Id = entity.Id,
                CadastralNumber = entity.CadastralNumber,
                Address = entity.Address,
                RegionName = entity.Region?.Name,
                TypeName = entity.RealEstateType?.Name,
                TotalArea = entity.TotalArea,
                PageTitle = "Удаление объекта"
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.RealEstateObjects.FindAsync(id);
            if (entity != null)
            {
                _context.RealEstateObjects.Remove(entity);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Объект удален";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool RealEstateObjectExists(int id)
        {
            return _context.RealEstateObjects.Any(e => e.Id == id);
        }

        private async Task PopulateDropDowns(object? selectedRegion = null, object? selectedType = null)
        {
            ViewBag.Regions = new SelectList(await _context.Regions.OrderBy(r => r.Name).ToListAsync(), "Id", "Name", selectedRegion);
            ViewBag.Types = new SelectList(await _context.RealEstateTypes.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", selectedType);
        }
    }
}