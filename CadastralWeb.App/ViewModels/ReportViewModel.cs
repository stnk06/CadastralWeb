using CadastralWeb.App.ViewModels.Base;

namespace CadastralWeb.App.ViewModels
{
    public class ReportViewModel : ViewModelBase
    {
        public List<ReportItem> Items { get; set; } = new List<ReportItem>();

        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        public ReportViewModel()
        {
            PageTitle = "Аналитический отчет";
        }
    }

    public class ReportItem
    {
        public string GroupName { get; set; } = string.Empty;
        public int ObjectCount { get; set; }          
        public decimal AverageCadastralValue { get; set; } 
        public decimal TotalCadastralValue { get; set; }   
        public decimal MinValue { get; set; }
        public decimal MaxValue { get; set; }
    }
}