using GorevTakipSistemi.Data;
using GorevTakipSistemi.ViewModels;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GorevTakipSistemi.Controllers
{
    [Authorize(Roles = "User")] 
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdString, out int currentUserId))
            {
                // Hata durumu, kullanıcı ID'si alınamazsa
                return RedirectToAction("Login", "Account");
            }

            var userTasks = _context.Tasks.Where(t => t.AssignedUserId == currentUserId);

            var viewModel = new UserDashboardViewModel
            {
                TotalTasks = userTasks.Count(),
                PendingTasks = userTasks.Count(t => t.Status == GorevTakipSistemi.Models.TaskStatus.Beklemede.ToString()),
                InProgressTasks = userTasks.Count(t => t.Status == GorevTakipSistemi.Models.TaskStatus.İşlemeAlındı.ToString()),
                CompletedTasks = userTasks.Count(t => t.Status == GorevTakipSistemi.Models.TaskStatus.Tamamlandı.ToString())
            };

            return View(viewModel);
        }
    }
}