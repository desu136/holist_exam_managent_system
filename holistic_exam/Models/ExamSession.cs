using System;

namespace HEMS.Models
{
    public class ExamSession
    {
        public int ExamSessionId { get; set; }

        public int StudentId { get; set; }
        public int ExamId { get; set; }

        public string SessionToken { get; set; } = null!;
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }

        public DateTime StartedAt { get; set; }
        public DateTime LastActivityAt { get; set; }

        public bool IsActive { get; set; }

        // Navigation (optional but good)
        public Student Student { get; set; }
        public Exam Exam { get; set; }
    }
}
