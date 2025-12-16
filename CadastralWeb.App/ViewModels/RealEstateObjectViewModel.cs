using CadastralWeb.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace CadastralWeb.App.ViewModels
{
    public class RealEstateObjectViewModel : ViewModelBase
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Кадастровый номер обязателен")]
        [Display(Name = "Кадастровый номер")]
        [RegularExpression(@"^\d{2}:\d{2}:\d{7}:\d{2,3}$", ErrorMessage = "Формат должен быть XX:XX:XXXXXXX:XX или XX:XX:XXXXXXX:XXX")]
        public string CadastralNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Адрес обязателен")]
        [Display(Name = "Адрес")]
        [MaxLength(255, ErrorMessage = "Длина адреса не может превышать 255 символов")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Необходимо выбрать регион")]
        [Display(Name = "Регион")]
        public int RegionId { get; set; }
        public string? RegionName { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать тип недвижимости")]
        [Display(Name = "Тип недвижимости")]
        public int TypeId { get; set; }
        public string? TypeName { get; set; }

        [Required(ErrorMessage = "Площадь обязательна")]
        [Display(Name = "Общая площадь (кв.м)")]
        [Range(0.1, double.MaxValue, ErrorMessage = "Площадь должна быть больше 0")]
        public decimal TotalArea { get; set; }

        [Display(Name = "Год постройки")]
        [Range(1700, 2100, ErrorMessage = "Укажите корректный год (1700-2100)")]
        public int? ConstructionYear { get; set; }

        [Display(Name = "Физический износ (%)")]
        [Range(0, 100, ErrorMessage = "Износ должен быть целым числом от 0 до 100")]
        public int? PhysicalWear { get; set; } 

        [Display(Name = "Широта")]
        [Range(-90.0, 90.0, ErrorMessage = "Широта должна быть числом от -90 до 90")]
        public double? Latitude { get; set; }

        [Display(Name = "Долгота")]
        [Range(-180.0, 180.0, ErrorMessage = "Долгота должна быть числом от -180 до 180")]
        public double? Longitude { get; set; }

        [Display(Name = "Автоматический расчет оценки")]
        public bool AutoCreateValuation { get; set; } = true;
    }
}