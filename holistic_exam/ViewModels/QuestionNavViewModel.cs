namespace HEMS.ViewModels
{
    public class QuestionNavViewModel
    {
        public int QuestionId { get; set; }
        public int QuestionNumber { get; set; }

        public bool IsAnswered { get; set; }
        public bool IsFlagged { get; set; }
        public int PageNumber { get; set; }
    }
}
