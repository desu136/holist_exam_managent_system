using HEMS.Models;
using Microsoft.EntityFrameworkCore;

namespace HEMS.Data
{
    public static class DbInitializer
    {
        public static void Seed(HEMSDbContext context)
        {
            context.Database.Migrate();

            // 1. Seed Roles
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { RoleName = "Admin" },
                    new Role { RoleName = "Student" }
                );
                context.SaveChanges();
            }

            // 2. Seed Admin User
            if (!context.Users.Any(u => u.Username == "admin"))
            {
                var adminRole = context.Roles.First(r => r.RoleName == "Admin");

                var adminUser = new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    RoleId = adminRole.RoleId,
                    Role = adminRole,   // ✅ THIS FIXES THE ERROR
                    CreatedAt = DateTime.UtcNow
                };


                context.Users.Add(adminUser);
                context.SaveChanges();
            }
            // 3. Seed Student User
            if (!context.Users.Any(u => u.Username == "student1"))
            {
                var studentRole = context.Roles.First(r => r.RoleName == "Student");

                var studentUser = new User
                {
                    Username = "student1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                    RoleId = studentRole.RoleId,
                    Role = studentRole,
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(studentUser);
                context.SaveChanges();

                var student = new Student
                {
                    FullName = "Test Student",
                    Gender = "Male",
                    UserId = studentUser.UserId,
                    User = studentUser
                };

                context.Students.Add(student);
                context.SaveChanges();
            }

        }
    }
}
