public class AdminExamSessionViewModel
{
    public int ExamSessionId { get; set; }

    public string StudentName { get; set; }
    public string ExamTitle { get; set; }

    public string IpAddress { get; set; }
    public string UserAgent { get; set; }

    public DateTime StartedAt { get; set; }
    public DateTime LastActivityAt { get; set; }

    public bool IsActive { get; set; }
}
