using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HEMS.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public required string FullName { get; set; }

        [Required]
        public required string Gender { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public  User? User { get; set; }
       
    }

}
