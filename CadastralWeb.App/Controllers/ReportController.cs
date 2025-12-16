using CadastralWeb.App.Services;
using CadastralWeb.App.ViewModels;
using CadastralWeb.Domain.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadastralWeb.App.Controllers
{
    public class ReportController : Controller
    {
        private readonly CadastralDbContext _context;

        public ReportController(CadastralDbContext context)
        {
            _context = context;
        }

        // Вспомогательный метод для получения данных (используется и для экрана, и для PDF)
        private async Task<List<ReportItem>> GetData(DateTime? dateFrom, DateTime? dateTo)
        {
            var query = _context.Valuations
                .Include(v => v.RealEstateObject)
                .ThenInclude(r => r.Region)
                .AsQueryable();

            if (dateFrom.HasValue) query = query.Where(v => v.ValuationDate >= dateFrom.Value);
            if (dateTo.HasValue) query = query.Where(v => v.ValuationDate <= dateTo.Value);

            return await query
                .GroupBy(v => v.RealEstateObject.Region.Name)
                .Select(g => new ReportItem
                {
                    GroupName = g.Key,
                    ObjectCount = g.Count(),
                    TotalCadastralValue = g.Sum(v => v.CadastralValue),
                    AverageCadastralValue = g.Average(v => v.CadastralValue),
                    MinValue = g.Min(v => v.CadastralValue),
                    MaxValue = g.Max(v => v.CadastralValue)
                })
                .OrderByDescending(x => x.TotalCadastralValue)
                .ToListAsync();
        }

        public async Task<IActionResult> Index(DateTime? dateFrom, DateTime? dateTo)
        {
            var data = await GetData(dateFrom, dateTo);
            var model = new ReportViewModel
            {
                Items = data,
                DateFrom = dateFrom,
                DateTo = dateTo,
                PageTitle = "Аналитика стоимости"
            };
            return View(model);
        }

        // ВОТ ЭТОТ МЕТОД, КОТОРЫЙ ОТСУТСТВОВАЛ
        public async Task<IActionResult> ExportToPdf(DateTime? dateFrom, DateTime? dateTo)
        {
            var data = await GetData(dateFrom, dateTo);
            var model = new ReportViewModel
            {
                Items = data,
                DateFrom = dateFrom,
                DateTo = dateTo
            };

            // Используем сервис для генерации
            var service = new PdfReportService();
            var pdfBytes = service.GenerateReport(model);

            return File(pdfBytes, "application/pdf", $"Report_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}