using CadastralWeb.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace CadastralWeb.App.ViewModels
{
    public class ValuationParameterLinkViewModel : ViewModelBase
    {
        [Required(ErrorMessage = "Необходимо выбрать оценку")]
        [Display(Name = "Оценка")]
        public int ValuationId { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать параметр")]
        [Display(Name = "Параметр")]
        public int ParameterId { get; set; }

        [Display(Name = "Название параметра")]
        public string? ParameterName { get; set; }

        [Display(Name = "Тип данных параметра")]
        public string? ParameterDataType { get; set; } 

        [Display(Name = "Значение")]
        [MaxLength(255, ErrorMessage = "Значение не может превышать 255 символов")]
        public string? ParameterValue { get; set; }
    }
}