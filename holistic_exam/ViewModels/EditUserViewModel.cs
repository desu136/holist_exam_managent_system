using System.ComponentModel.DataAnnotations;

namespace HEMS.ViewModels
{
    public class EditUserViewModel
    {
        public int UserId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public int RoleId { get; set; }

        // Optional: only change if provided
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }
    }
}
