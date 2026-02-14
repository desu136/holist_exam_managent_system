public class AdminResultDetailsViewModel
{
    public int ExamId { get; set; }
    public string StudentName { get; set; } = "";
    public string ExamTitle { get; set; } = "";

    public List<QuestionResultRow> Questions { get; set; } = new();
}

public class QuestionResultRow
{
    public int QuestionNumber { get; set; }
    public string QuestionText { get; set; } = "";

    public string CorrectAnswer { get; set; } = "";
    public string? StudentAnswer { get; set; }

    public bool IsCorrect { get; set; }
}
