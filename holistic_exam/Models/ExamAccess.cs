using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HEMS.Models
{
    public class ExamAccess
    {
        [Key]
        public int ExamAccessId { get; set; }

        public int ExamId { get; set; }

        [Required]
        public required string ExamPasswordHash { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("ExamId")]
        public required Exam Exam { get; set; }
    }
}
