using CadastralWeb.App.ViewModels.Base;

namespace CadastralWeb.App.ViewModels.Users
{
    public class UserListViewModel : ViewModelBase
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}