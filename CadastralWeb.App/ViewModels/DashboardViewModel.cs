using CadastralWeb.App.ViewModels.Base;

namespace CadastralWeb.App.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        public int TotalObjects { get; set; }
        public int TotalRegions { get; set; }
        public int TotalValuations { get; set; }
        public int TotalDocuments { get; set; }
        public DateTime LastUpdated { get; set; }

        public List<RecentActivityItem> RecentActivities { get; set; } = new List<RecentActivityItem>();

        public DashboardViewModel()
        {
            PageTitle = "Главная страница"; 
        }
    }

    public class RecentActivityItem
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Type { get; set; } = "Info";
        public int EntityId { get; set; }
    }
}