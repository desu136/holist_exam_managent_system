using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HEMS.Models
{
    public class StudentExam
    {
        [Key]
        public int StudentToExamId { get; set; }

       

        public int StudentId { get; set; }
        public Student? Student { get; set; }   // ✅ nullable

        public int ExamId { get; set; }
        public Exam? Exam { get; set; }         // ✅ nullable

        public DateTime StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }

    }
}
