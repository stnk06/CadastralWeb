using CadastralWeb.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace CadastralWeb.App.ViewModels
{
    public class ValuationParameterViewModel : ViewModelBase
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название параметра обязательно")]
        [Display(Name = "Название параметра")]
        [MaxLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Тип данных обязателен")]
        [Display(Name = "Тип данных")]
        [MaxLength(50, ErrorMessage = "Тип данных не может превышать 50 символов")]
        public string DataType { get; set; } = "String";
    }
}