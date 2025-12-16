using CadastralWeb.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace CadastralWeb.App.ViewModels
{
    public class RegionViewModel : ViewModelBase
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название региона обязательно для заполнения")]
        [Display(Name = "Название")]
        [MaxLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Код региона")]
        [MaxLength(20, ErrorMessage = "Код не может превышать 20 символов")]
        public string? Code { get; set; }
    }
}