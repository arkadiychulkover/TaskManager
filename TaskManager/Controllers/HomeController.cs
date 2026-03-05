using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Interfaces;
using TaskManager.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace TaskManager.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITasksP _tasksP;
        private readonly IUser _user;

        public HomeController(ITasksP tasksP, IUser user)
        {
            _tasksP = tasksP;
            _user = user;
        }

        [Authorize]
        public async Task<IActionResult> Index(bool? completed)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var tasks = await _tasksP.GetTasksByUserId(userId);

            if (completed.HasValue)
            {
                tasks = tasks.Where(t => t.IsCompleted == completed.Value);
            }

            return View(tasks);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddTask(string name, string description)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                await _tasksP.CreateTask(new TaskP
                {
                    Name = name,
                    Description = description,
                    IsCompleted = false,
                    UserId = userId
                });
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public IActionResult Filter(bool completed)
        {
            return RedirectToAction("Index", new { completed = completed });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> FlipTask(int id)
        {
            var task = await _tasksP.GetTaskById(id);

            if (task != null)
            {
                await _tasksP.ChangeConditionTaskP(id, !task.IsCompleted);
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> DeleteTask(int id)
        {
            await _tasksP.DeleteTask(id);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _user.GetUserByEmail(email);

            if (user != null && user.Password == password)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Email),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
                };

                var identity = new ClaimsIdentity(claims, "login");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(principal);

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            if (ModelState.IsValid)
            {
                await _user.CreateUser(user);
                return RedirectToAction(nameof(Login));
            }

            return View(user);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}