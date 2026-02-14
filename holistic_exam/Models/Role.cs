using System.ComponentModel.DataAnnotations;

namespace HEMS.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        public required string RoleName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
