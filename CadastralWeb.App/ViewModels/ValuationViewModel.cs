using CadastralWeb.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace CadastralWeb.App.ViewModels
{
    public class ValuationViewModel : ViewModelBase
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать объект недвижимости")]
        [Display(Name = "Объект недвижимости")]
        public int ObjectId { get; set; }

        [Display(Name = "Адрес объекта")]
        public string? RealEstateObjectAddress { get; set; }

        [Required(ErrorMessage = "Дата оценки обязательна")]
        [Display(Name = "Дата оценки")]
        [DataType(DataType.Date)]
        public DateTime ValuationDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Кадастровая стоимость обязательна")]
        [Display(Name = "Кадастровая стоимость")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Стоимость должна быть больше 0")]
        [DataType(DataType.Currency)]
        public decimal CadastralValue { get; set; }

        [Required(ErrorMessage = "Метод оценки обязателен")]
        [Display(Name = "Метод оценки")]
        [MaxLength(100, ErrorMessage = "Длина не может превышать 100 символов")]
        public string ValuationMethod { get; set; } = string.Empty;
    }
}