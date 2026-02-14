public class AdminExamResultsViewModel
{
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = "";

    public List<AdminExamResultRowViewModel> Results { get; set; }
        = new();
}
