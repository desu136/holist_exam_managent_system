using System.ComponentModel.DataAnnotations;

namespace HEMS.Models
{
    public class Choice
    {
        public int ChoiceId { get; set; }

        [Required]
        public string ChoiceText { get; set; } = string.Empty;

        public bool IsAnswer { get; set; }

        public int QuestionId { get; set; }

        public Question? Question { get; set; }
       
    }
}
