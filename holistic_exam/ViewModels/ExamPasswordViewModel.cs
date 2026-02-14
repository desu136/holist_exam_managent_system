using System.ComponentModel.DataAnnotations;

namespace HEMS.ViewModels
{
    public class ExamPasswordViewModel
    {
        public int ExamId { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public required string ExamPassword { get; set; }
    }
}
