using System.ComponentModel.DataAnnotations;

namespace HEMS.Models
{
    public class CreateStudentViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Gender { get; set; }
    }
}
