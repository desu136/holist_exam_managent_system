using HEMS.Models;
using System.Collections.Generic;

namespace HEMS.ViewModels
{
    public class TakeExamViewModel
    {
        public int ExamId { get; set; }

        // Paging support
        public int CurrentPage { get; set; }
        public int QuestionsPerPage { get; set; } = 1; // default to 1
        public int TotalPages { get; set; }

        // Multiple questions per page
        public List<QuestionViewModel> Questions { get; set; } = new();

        // Timer
        public int RemainingSeconds { get; set; }

        // Navigation panel
        public List<QuestionNavViewModel> Navigation { get; set; } = new();
        public string ExamTitle { get; internal set; }
    }

    // Nested question view model
    public class QuestionViewModel
    {
        public int QuestionId { get; set; }
        public int QuestionNumber { get; set; }
        public string QuestionText { get; set; } = string.Empty;

        public List<Choice> Choices { get; set; } = new();
        public int? SelectedChoiceId { get; set; }

        public int MarkWeight { get; set; }
        public bool IsAnswered { get; set; }
        public bool IsFlagged { get; set; }
    }
}