using CadastralWeb.App.ViewModels.Base;
using System.ComponentModel.DataAnnotations;

namespace CadastralWeb.App.ViewModels.Users
{
    public class CreateUserViewModel : ViewModelBase
    {
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат Email")]
        [Display(Name = "Email сотрудника")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        [MinLength(4, ErrorMessage = "Минимум 4 символа")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Необходимо выбрать роль")]
        [Display(Name = "Роль в системе")]
        public string Role { get; set; } = "User";

        public CreateUserViewModel()
        {
            PageTitle = "Регистрация сотрудника";
        }
    }
}