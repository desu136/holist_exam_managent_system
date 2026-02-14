using System.ComponentModel.DataAnnotations;

namespace HEMS.Models
{
    public class Question
    {
        public int QuestionId { get; set; }

        [Required]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
       
        
        public int MarkWeight { get; set; }

        public int ExamId { get; set; }
        public Exam? Exam { get; set; } = null!;

        public ICollection<Choice> Choices { get; set; } = new List<Choice>();
    }
}
