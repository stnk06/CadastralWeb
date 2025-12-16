using CadastralWeb.App.ViewModels.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadastralWeb.App.Controllers
{
    [Authorize(Roles = "Admin")] // Доступ только для роли Admin
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userViewModels = new List<UserListViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new UserListViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? "Без email",
                    Role = roles.FirstOrDefault() ?? "Без роли", // Берем первую роль для простоты
                    PageTitle = "Сотрудники"
                });
            }

            return View(userViewModels);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            return View(new CreateUserViewModel { PageTitle = "Новый сотрудник" });
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Проверка на существование
                if (await _userManager.FindByEmailAsync(model.Email) != null)
                {
                    ModelState.AddModelError("Email", "Пользователь с таким Email уже существует");
                    return View(model);
                }

                var user = new IdentityUser { UserName = model.Email, Email = model.Email, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Назначение роли
                    // Сначала убедимся, что роль существует (на всякий случай)
                    if (!await _roleManager.RoleExistsAsync(model.Role))
                    {
                        // В реальном приложении лучше вернуть ошибку, но пока создадим
                        await _roleManager.CreateAsync(new IdentityRole(model.Role));
                    }

                    await _userManager.AddToRoleAsync(user, model.Role);
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var model = new UserListViewModel
            {
                Id = user.Id,
                Email = user.Email,
                Role = roles.FirstOrDefault() ?? "-",
                PageTitle = "Увольнение сотрудника"
            };

            return View(model);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return RedirectToAction("Index");

            // ЗАЩИТА: Проверка последнего администратора
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                {
                    // Нельзя удалить последнего админа
                    // Можно передать ошибку через TempData или ViewBag, но для простоты пока вернемся
                    // В идеале показать страницу ошибки или сообщение на Index
                    TempData["Error"] = "Нельзя удалить последнего администратора системы!";
                    return RedirectToAction("Index");
                }
            }

            // Нельзя удалить самого себя (опционально, но логично)
            if (user.UserName == User.Identity?.Name)
            {
                TempData["Error"] = "Вы не можете удалить свою учетную запись!";
                return RedirectToAction("Index");
            }

            await _userManager.DeleteAsync(user);
            return RedirectToAction("Index");
        }
    }
}