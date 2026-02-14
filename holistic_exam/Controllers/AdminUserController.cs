using HEMS.Data;
using HEMS.Models;
using HEMS.Services;
using HEMS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[Authorize] // or your session-based Admin check
public class AdminUserController : Controller
{  
    private readonly HEMSDbContext _context;

    public AdminUserController(HEMSDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var users = _context.Users
            .Include(u => u.Role)
            .AsNoTracking()
            .ToList();

        return View(users);
    }


    // GET: Create User
    public IActionResult Create()
    {
        ViewBag.Roles = _context.Roles.ToList();
        return View();
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateStudentViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var studentRole = _context.Roles.First(r => r.RoleName == "Student");

        // 1️⃣ Build base username from full name
        string baseUsername = model.FullName
            .Trim()
            .ToLower()
            .Replace(" ", ".");

        // 2️⃣ Ensure uniqueness
        string username = baseUsername;
        int counter = 1;

        while (_context.Users.Any(u => u.Username == username))
        {
            username = baseUsername + counter;
            counter++;
        }

        // 3️⃣ Default password
        string password = baseUsername + "123";

        // 4️⃣ Create User
        var user = new User
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            RoleId = studentRole.RoleId,
            IsActive = true,
            MustChangePassword = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        // 5️⃣ Create Student
        var student = new Student
        {
            FullName = model.FullName,
            Gender = model.Gender,
            UserId = user.UserId
        };

        _context.Students.Add(student);
        _context.SaveChanges();

        TempData["Credentials"] =
            $"Username: {username} | Password: {password}";

        return RedirectToAction("Index");
    }



    [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.UserId == id);

            if (user == null)
                return NotFound();

            ViewBag.Roles = _context.Roles.ToList();

            var vm = new EditUserViewModel
            {
                UserId = user.UserId,
                Username = user.Username,
                RoleId = user.RoleId
            };

            return View(vm);
        

    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(EditUserViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Roles = _context.Roles.ToList();
            return View(vm);
        }

        var user = _context.Users
            .FirstOrDefault(u => u.UserId == vm.UserId);

        if (user == null)
            return NotFound();

        user.Username = vm.Username;
        user.RoleId = vm.RoleId;

        if (!string.IsNullOrWhiteSpace(vm.NewPassword))
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.NewPassword);
        }

        _context.SaveChanges();

        return RedirectToAction("Index");
    }
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var user = _context.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.UserId == id);

        if (user == null)
            return NotFound();

        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var user = _context.Users
            .FirstOrDefault(u => u.UserId == id);

        if (user == null)
            return NotFound();

        // 🔍 Check if this user is a student
        var student = _context.Students
            .FirstOrDefault(s => s.UserId == user.UserId);

        if (student != null)
        {
            bool hasAttempts = _context.ExamAttempts
                .Any(a => a.StudentId == student.StudentId);

            if (hasAttempts)
            {
                TempData["Error"] = "Cannot delete user with exam history.";
                return RedirectToAction("Index");
            }

            // remove student first
            _context.Students.Remove(student);
        }

        _context.Users.Remove(user);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult ResetPassword(int id)
    {
        var user = _context.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.UserId == id);

        if (user == null)
            return NotFound();

        // Generate new password
        string newPassword = user.Username + "123";

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.MustChangePassword = true;

        _context.SaveChanges();

        TempData["ResetPasswordInfo"] =
            $"Username: {user.Username} | New Password: {newPassword}";

        return RedirectToAction("Index");
    }

}
