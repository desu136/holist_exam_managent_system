using HEMS.Data;
using HEMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HEMS.ViewModels;
using HEMS.Reports;
using QuestPDF.Fluent;
using BCrypt.Net;

public class AdminExamController : Controller
{
    private readonly HEMSDbContext _context;

    public AdminExamController(HEMSDbContext context)
    {
        _context = context;
    }

    // List all exams
    public IActionResult Index()
    {
        var exams = _context.Exams
            .Include(e => e.ExamAccesses)
            .ToList();

        return View(exams);
    }

    // GET: Create Exam
    public IActionResult Create()
    {
        return View();
    }

    // POST: Create Exam
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Exam exam)
    {
        if (!ModelState.IsValid)
            return View(exam);

        exam.ExamStatus = "Draft";
        _context.Exams.Add(exam);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // Publish Exam
    public IActionResult Publish(int id)
    {
        var exam = _context.Exams.Find(id);
        if (exam == null)
            return NotFound();

        exam.ExamStatus = "Published";
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // GET: Set Password
    public IActionResult SetPassword(int id)
    {
        var exam = _context.Exams.Find(id);
        if (exam == null)
            return NotFound();

        ViewBag.ExamId = id;
        ViewBag.ExamTitle = exam.ExamTitle;

        return View();
    }

    // POST: Set Password
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetPassword(int examId, string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError("", "Password is required.");
            ViewBag.ExamId = examId;
            return View();
        }

        var exam = _context.Exams.Find(examId);
        if (exam == null)
            return NotFound();

        var access = _context.ExamAccesses
            .FirstOrDefault(e => e.ExamId == examId);

        if (access == null)
        {
            access = new ExamAccess
            {
                ExamId = examId,
                Exam = exam,
                ExamPasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.ExamAccesses.Add(access);
        }
        else
        {
            access.ExamPasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            access.IsActive = true;
        }

        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // GET: Edit Exam
    public IActionResult Edit(int id)
    {
        var exam = _context.Exams.Find(id);
        if (exam == null)
            return NotFound();

        return View(exam);
    }

    // POST: Edit Exam
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Exam exam)
    {
        if (id != exam.ExamId)
            return NotFound();

        if (!ModelState.IsValid)
            return View(exam);

        _context.Exams.Update(exam);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // GET: Deactivate Exam Access
    public IActionResult Deactivate(int id)
    {
        var access = _context.ExamAccesses.FirstOrDefault(a => a.ExamId == id);
        if (access == null)
            return NotFound();

        access.IsActive = false;
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // GET: Activate Exam Access
    public IActionResult Activate(int id)
    {
        var access = _context.ExamAccesses.FirstOrDefault(a => a.ExamId == id);
        if (access == null)
            return NotFound();

        access.IsActive = true;
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Analytics(int examId)
    {
        var exam = _context.Exams
            .AsNoTracking()
            .FirstOrDefault(e => e.ExamId == examId);

        if (exam == null)
            return NotFound();

        var results = _context.ExamResults
            .Where(r => r.ExamId == examId)
            .AsNoTracking()
            .ToList();

        if (!results.Any())
        {
            return View(new AdminExamAnalyticsViewModel
            {
                ExamId = examId,
                ExamTitle = exam.ExamTitle,
                TotalStudents = 0,
                SubmittedCount = 0,
                PassCount = 0,
                FailCount = 0,
                AverageScore = 0,
                HighestScore = 0,
                LowestScore = 0,
                PassRate = 0,
                Scores = new List<double>()
            });
        }

        const double PASS_MARK = 50.0;

        int passCount = results.Count(r => (double)r.Percentage >= PASS_MARK);
        int failCount = results.Count - passCount;

        var vm = new AdminExamAnalyticsViewModel
        {
            ExamId = examId,
            ExamTitle = exam.ExamTitle,

            TotalStudents = results.Count,
            SubmittedCount = results.Count,

            AverageScore = Math.Round(
                results.Average(r => (double)r.Percentage), 2
            ),

            HighestScore = Math.Round(
                results.Max(r => (double)r.Percentage), 2
            ),

            LowestScore = Math.Round(
                results.Min(r => (double)r.Percentage), 2
            ),

            PassCount = passCount,
            FailCount = failCount,

            Scores = results
                .Select(r => (double)r.Percentage)
                .ToList()
        };

        vm.PassRate = Math.Round(
            (double)vm.PassCount / vm.TotalStudents * 100, 2
        );

        return View(vm);
    }

    public IActionResult Results(int examId)
    {
        var exam = _context.Exams.Find(examId);
        if (exam == null)
            return NotFound();

        var rows = _context.ExamResults
            .Include(r => r.Student)
                .ThenInclude(s => s.User)
            .Where(r => r.ExamId == examId)
            .Select(r => new AdminExamResultRowViewModel
            {
                ExamResultId = r.ExamResultId,
                StudentId = r.StudentId,
                StudentName = r.Student.User.Username,
                Score = r.Score,
                Percentage = r.Percentage,
                Status = r.Percentage >= 50 ? "Pass" : "Fail"
            })
            .ToList();

        var vm = new AdminExamResultsViewModel
        {
            ExamId = examId,
            ExamTitle = exam.ExamTitle,
            Results = rows
        };

        return View(vm); 
    }




    public IActionResult ResultDetails(int resultId)
    {
        var result = _context.ExamResults
            .Include(r => r.Student)
            .Include(r => r.Exam)
            .FirstOrDefault(r => r.ExamResultId == resultId);

        if (result == null)
            return NotFound();

        var questions = _context.Questions
            .Include(q => q.Choices)
            .Where(q => q.ExamId == result.ExamId)
            .OrderBy(q => q.QuestionId)
            .ToList();

        var attempts = _context.ExamAttempts
            .Where(a =>
                a.ExamId == result.ExamId &&
                a.StudentId == result.StudentId)
            .ToList();

        var vm = new AdminResultDetailsViewModel
        {
            ExamId = result.ExamId,
            StudentName = result.Student.FullName,
            ExamTitle = result.Exam.ExamTitle
        };

        int index = 1;

        foreach (var q in questions)
        {
            var attempt = attempts.FirstOrDefault(a => a.QuestionId == q.QuestionId);

            var correctChoice = q.Choices.First(c => c.IsAnswer);

            var studentChoice = attempt?.ChoiceId != null
                ? q.Choices.FirstOrDefault(c => c.ChoiceId == attempt.ChoiceId)
                : null;

            vm.Questions.Add(new QuestionResultRow
            {
                QuestionNumber = index++,
                QuestionText = q.QuestionText,

                CorrectAnswer = correctChoice.ChoiceText,
                StudentAnswer = studentChoice?.ChoiceText ?? "Not Answered",

                IsCorrect = attempt?.IsCorrect ?? false
            });
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RegenerateResults(int examId)
    {
        var exam = _context.Exams
            .Include(e => e.Questions)
                .ThenInclude(q => q.Choices)
            .FirstOrDefault(e => e.ExamId == examId);

        if (exam == null)
            return NotFound();

        // All attempts for this exam
        var attempts = _context.ExamAttempts
            .Where(a => a.ExamId == examId)
            .ToList();

        // Group by student
        var groupedAttempts = attempts
            .GroupBy(a => a.StudentId);

        foreach (var group in groupedAttempts)
        {
            int studentId = group.Key;

            int correctCount = 0;
            decimal totalMarks = 0;

            foreach (var attempt in group)
            {
                var correctChoice = _context.Choices
                    .FirstOrDefault(c =>
                        c.QuestionId == attempt.QuestionId &&
                        c.IsAnswer);

                bool isCorrect =
                    correctChoice != null &&
                    attempt.ChoiceId == correctChoice.ChoiceId;

                attempt.IsCorrect = isCorrect;

                if (isCorrect)
                {
                    var q = exam.Questions
                        .First(x => x.QuestionId == attempt.QuestionId);

                    totalMarks += q.MarkWeight;
                    correctCount++;
                }
            }

            int totalQuestions = exam.Questions.Count;
            decimal percentage = totalQuestions == 0
                ? 0
                : (totalMarks / exam.Questions.Sum(q => q.MarkWeight)) * 100;

            var result = _context.ExamResults
                .FirstOrDefault(r =>
                    r.ExamId == examId &&
                    r.StudentId == studentId);

            if (result == null)
            {
                result = new ExamResult
                {
                    ExamId = examId,
                    StudentId = studentId
                };
                _context.ExamResults.Add(result);
            }

            result.Score = totalMarks;
            result.Percentage = percentage;
            result.UpdatedAt = DateTime.Now;
        }

        _context.SaveChanges();

        TempData["Success"] = "Results regenerated successfully.";

        return RedirectToAction("Results", new { examId });
    }


    public IActionResult SelectExamForQuestions()
    {
        var exams = _context.Exams
            .OrderByDescending(e => e.ExamId)
            .ToList();

        return View(exams);
    }

    public IActionResult SelectExamForResults()
    {
        var exams = _context.Exams
            .OrderByDescending(e => e.ExamId)
            .ToList();

        return View(exams);
    }

    public IActionResult SelectExamForAnalytics()
    {
        var exams = _context.Exams
            .OrderByDescending(e => e.ExamId)
            .ToList();

        return View(exams);
    }


public IActionResult DownloadAnalyticsPdf(int examId)
{
    var exam = _context.Exams.FirstOrDefault(e => e.ExamId == examId);
    if (exam == null)
        return NotFound();

    var results = _context.ExamResults
        .Where(r => r.ExamId == examId)
        .ToList();

    var vm = new AdminExamAnalyticsViewModel
    {
        ExamId = examId,
        ExamTitle = exam.ExamTitle,

        TotalStudents = results.Count,
        PassCount = results.Count(r => r.Percentage >= 50),
        FailCount = results.Count(r => r.Percentage < 50),

        AverageScore = results.Any()
            ? Math.Round(results.Average(r => (double)r.Percentage), 2)
            : 0,

        HighestScore = results.Any()
            ? Math.Round((double)results.Max(r => r.Percentage), 2)
            : 0,

        LowestScore = results.Any()
            ? Math.Round((double)results.Min(r => r.Percentage), 2)
            : 0
    };

    vm.PassRate = vm.TotalStudents > 0
        ? Math.Round((double)vm.PassCount / vm.TotalStudents * 100, 2)
        : 0;

    string adminName =
        HttpContext.Session.GetString("Username") ?? "Admin";

    var report = new AdminExamSummaryReport(vm, adminName);
    var pdf = report.GeneratePdf();

    return File(
        pdf,
        "application/pdf",
        $"Exam_{exam.ExamTitle}_Analytics.pdf"
    );
}

    public IActionResult ActiveSessions()
    {
        var sessions = _context.ExamSessions
            .Include(s => s.Student)
            .Include(s => s.Exam)
            .Where(s => s.IsActive)
            .OrderByDescending(s => s.LastActivityAt)
            .Select(s => new AdminExamSessionViewModel
            {
                ExamSessionId = s.ExamSessionId,
                StudentName = s.Student.FullName,
                ExamTitle = s.Exam.ExamTitle,

                IpAddress = s.IpAddress,
                UserAgent = s.UserAgent,

                StartedAt = s.StartedAt,
                LastActivityAt = s.LastActivityAt,
                IsActive = s.IsActive
            })
            .AsNoTracking()
            .ToList();

        return View(sessions);
    }
    [HttpPost]
    public IActionResult TerminateSession(int sessionId)
    {
        var session = _context.ExamSessions
            .FirstOrDefault(s => s.ExamSessionId == sessionId);

        if (session != null)
        {
            session.IsActive = false;
            _context.SaveChanges();
        }

        return RedirectToAction("ActiveSessions");
    }


}