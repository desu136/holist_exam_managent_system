using System.ComponentModel.DataAnnotations;

namespace HEMS.Models
{
    public class Exam
    {
        [Key]
        public int ExamId { get; set; }

        [Required]
        public required string ExamTitle { get; set; }

        public int DurationMinutes { get; set; }

        public string? Description { get; set; }
      

        // Draft | Published | Closed
        public string ExamStatus { get; set; } = "Draft";
        public ICollection<ExamAccess>? ExamAccesses { get; set; } = new List<ExamAccess>();
        public ICollection<Question> Questions { get; set; }
     = new List<Question>();
    }
}
