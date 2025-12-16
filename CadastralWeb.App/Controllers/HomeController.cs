using CadastralWeb.App.ViewModels;
using CadastralWeb.Domain.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CadastralWeb.App.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CadastralDbContext _context;

        public HomeController(ILogger<HomeController> logger, CadastralDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Получаем последние 5 объектов
            var recentObjects = await _context.RealEstateObjects
                .OrderByDescending(x => x.Id) // Предполагаем, что новые ID больше
                .Take(5)
                .Select(x => new RecentActivityItem
                {
                    Title = "Новый объект",
                    Description = $"{x.CadastralNumber} ({x.Address})",
                    Date = DateTime.Now, // В идеале хранить CreatedAt в БД
                    Type = "Object",
                    EntityId = x.Id
                })
                .ToListAsync();

            var dashboardViewModel = new DashboardViewModel
            {
                TotalObjects = await _context.RealEstateObjects.CountAsync(),
                TotalRegions = await _context.Regions.CountAsync(),
                TotalValuations = await _context.Valuations.CountAsync(),
                TotalDocuments = await _context.Documents.CountAsync(), // Считаем документы
                LastUpdated = DateTime.Now,
                RecentActivities = recentObjects
            };

            return View(dashboardViewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}