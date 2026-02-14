using HEMS.Data;
using HEMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace HEMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly HEMSDbContext _context;

        public AccountController(HEMSDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 1️⃣ Load user WITH role
            var user = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Username == model.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View(model);
            }

            // 2️⃣ SESSION (keep this – exam logic depends on it)
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role.RoleName);

            if (user.Role.RoleName == "Student")
            {
                var student = _context.Students
                    .FirstOrDefault(s => s.UserId == user.UserId);

                if (student != null)
                {
                    HttpContext.Session.SetString(
                        "StudentId",
                        student.StudentId.ToString()
                    );
                }
            }

            // 3️⃣ CREATE CLAIMS (🔥 THIS WAS MISSING 🔥)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.RoleName)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // 4️⃣ SIGN IN (🔥 THIS FIXES AUTH ERROR 🔥)
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // 5️⃣ REDIRECT BASED ON ROLE
            if (user.Role.RoleName == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            else
            {
                return RedirectToAction("Home", "Student");
            }
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
