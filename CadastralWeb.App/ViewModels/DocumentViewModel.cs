using CadastralWeb.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace CadastralWeb.App.ViewModels
{
    public class DocumentViewModel : ViewModelBase
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать объект недвижимости")]
        [Display(Name = "Объект недвижимости")]
        public int ObjectId { get; set; }

        [Display(Name = "Адрес объекта")]
        public string? RealEstateObjectAddress { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать тип документа")]
        [Display(Name = "Тип документа")]
        public int TypeId { get; set; }

        [Display(Name = "Тип документа")]
        public string? DocumentTypeName { get; set; }

        [Required(ErrorMessage = "Номер документа обязателен")]
        [Display(Name = "Номер документа")]
        [MaxLength(50, ErrorMessage = "Номер документа не может превышать 50 символов")]
        public string DocumentNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата выдачи обязательна")]
        [Display(Name = "Дата выдачи")]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; } = DateTime.Today;
    }
}