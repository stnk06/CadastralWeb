using CadastralWeb.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace CadastralWeb.App.ViewModels
{
    public class DocumentTypeViewModel : ViewModelBase
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название типа документа обязательно")]
        [Display(Name = "Название типа")]
        [MaxLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        public string Name { get; set; } = string.Empty;
    }
}