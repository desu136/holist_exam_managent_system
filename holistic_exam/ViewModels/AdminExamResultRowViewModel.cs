public class AdminExamResultRowViewModel
{
   
    public int ExamResultId { get; set; }

    public string StudentName { get; set; } = "";

    public decimal Score { get; set; }

    public decimal Percentage { get; set; }

    public bool IsPassed { get; set; }
    public int StudentId { get;  set; }
    public string Status { get; set; } = "";
}
