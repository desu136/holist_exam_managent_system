namespace HEMS.ViewModels
{
    public class AdminExamAnalyticsViewModel
    {
        public int ExamId { get; set; }
        public string? ExamTitle { get; set; }

        public int TotalStudents { get; set; }
        public int SubmittedCount { get; set; }

        public double AverageScore { get; set; }
        public double HighestScore { get; set; }
        public double LowestScore { get; set; }

        public double PassRate { get; set; }

        // For charts
        public List<double> Scores { get; set; } = new();
        public int PassCount { get; set; }
        public int FailCount { get; set; }
    }
}
