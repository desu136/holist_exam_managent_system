
using System.ComponentModel.DataAnnotations;

namespace HEMS.ViewModels
{
    public class CreateUserViewModel
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public int RoleId { get; set; }

        public string? Email { get; set; }
        public string? Phone { get; set; }

        // Only for Student
        public string? FullName { get; set; }
        public string? Gender { get; set; }
    }
}

