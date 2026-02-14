namespace HEMS.ViewModels
{
    public class StudentExamResultViewModel
    {
        public string StudentName { get; set; }
        public string ExamTitle { get; set; }

        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }

        public decimal Score { get; set; }
        public decimal Percentage { get; set; }
        public string Grade { get; set; }

        public bool IsPassed { get; set; }

        public List<StudentQuestionResultViewModel> Questions { get; set; }
            = new();
    }

    public class StudentQuestionResultViewModel
    {
        public string QuestionText { get; set; }
        public string SelectedChoice { get; set; }
        public string CorrectChoice { get; set; }
        public bool IsCorrect { get; set; }
    }
}
