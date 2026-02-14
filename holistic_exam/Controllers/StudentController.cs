using BCrypt.Net;
using HEMS.Data;
using HEMS.Filters;
using HEMS.Models;
using HEMS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HEMS.Reports;
using QuestPDF.Fluent;
namespace HEMS.Controllers
{
    [AuthorizeSession]
    public class StudentController : Controller
    {
        private readonly HEMSDbContext _context;

        public StudentController(HEMSDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult ChangeCredentials()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = _context.Users.Find(userId.Value);
            if (user == null)
                return Unauthorized();

            var vm = new ChangeCredentialsViewModel
            {
                Username = user.Username
            };

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeCredentials(ChangeCredentialsViewModel vm)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var user = _context.Users.Find(userId.Value);
            if (user == null)
                return Unauthorized();

            if (!ModelState.IsValid)
                return View(vm);

            // 🔐 Verify current password
            if (!BCrypt.Net.BCrypt.Verify(vm.CurrentPassword, user.PasswordHash))
            {
                ModelState.AddModelError("", "Current password is incorrect.");
                return View(vm);
            }

            // 🔎 Check username uniqueness
            bool usernameExists = _context.Users
                .Any(u => u.Username == vm.Username && u.UserId != user.UserId);

            if (usernameExists)
            {
                ModelState.AddModelError("Username", "Username already taken.");
                return View(vm);
            }

            // ✅ Update
            user.Username = vm.Username;
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.NewPassword);

            _context.SaveChanges();

            // 🔁 Update session username
            HttpContext.Session.SetString("Username", user.Username);

            TempData["Success"] = "Credentials updated successfully.";

            return RedirectToAction("Home");
        }


        public IActionResult MyExam()
        {
            var exams = _context.Exams
                .Where(e => e.ExamStatus == "Published")
                .OrderByDescending(e => e.ExamId)
                .ToList();

            return View(exams);
        }

        public IActionResult Home()
        {
            return View();
        }


        public IActionResult EnterExamPassword(int examId)
        {
            var model = new ExamPasswordViewModel
            {
                ExamId = examId,
                ExamPassword = string.Empty
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult EnterExamPassword(ExamPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var student = _context.Students
                .FirstOrDefault(s => s.UserId == userId.Value);

            if (student == null)
                return Unauthorized();

            // 🔐 Validate exam password
            var examAccess = _context.ExamAccesses
                .FirstOrDefault(e => e.ExamId == model.ExamId && e.IsActive);

            if (examAccess == null ||
                !BCrypt.Net.BCrypt.Verify(model.ExamPassword, examAccess.ExamPasswordHash))
            {
                ModelState.AddModelError("", "Invalid exam password.");
                return View(model);
            }

            // ⏱️ Create StudentExam ONLY ONCE
            var studentExam = _context.StudentExams
             .FirstOrDefault(se => se.StudentId == student.StudentId &&
                           se.ExamId == model.ExamId);

            if (studentExam == null)
            {
                studentExam = new StudentExam
                {
                    StudentId = student.StudentId,
                    ExamId = model.ExamId,
                    StartDateTime = DateTime.Now
                };

                _context.StudentExams.Add(studentExam);
                _context.SaveChanges();
            }


            // ✅ ALWAYS go to TakeExam
            return RedirectToAction("TakeExam", new { examId = model.ExamId });
        }



        public IActionResult StartExam(int examId)
        {
            int studentId = int.Parse(
                HttpContext.Session.GetString("StudentId")
            );

            var existingAttempt = _context.StudentExams
                .FirstOrDefault(se =>
                    se.StudentId == studentId &&
                    se.ExamId == examId
                );

            if (existingAttempt != null)
            {
                return RedirectToAction("TakeExam", new { examId });
            }

            var student = _context.Students.Find(studentId);
            var exam = _context.Exams.Find(examId);

            if (student == null || exam == null)
                return NotFound();

            var studentExam = new StudentExam
            {
                StudentId = studentId,
                Student = student,
                ExamId = examId,
                Exam = exam,
                StartDateTime = DateTime.UtcNow
            };

            _context.StudentExams.Add(studentExam);
            _context.SaveChanges();


            return RedirectToAction("TakeExam", new { examId });
        }




        public IActionResult TakeExam(int examId, int page = 1)
        {
            var now = DateTime.UtcNow;

            // 🔐 Auth
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var student = _context.Students.FirstOrDefault(s => s.UserId == userId.Value);
            if (student == null)
                return Unauthorized();

            var exam = _context.Exams.FirstOrDefault(e => e.ExamId == examId);
            if (exam == null)
                return NotFound();

            // =====================================================
            // ✅ NEW: PREVENT RE-TAKING EXAM
            // =====================================================
            bool alreadyTaken = _context.ExamResults
                .Any(r => r.StudentId == student.StudentId && r.ExamId == examId);

            if (alreadyTaken)
            {
                return RedirectToAction("ExamResult", "Student", new { examId });
            }
            // =====================================================

            // 🧠 Session handling
            var currentToken = HttpContext.Session.GetString("ExamSessionToken");

            var activeSession = _context.ExamSessions.FirstOrDefault(s =>
                s.StudentId == student.StudentId &&
                s.ExamId == examId &&
                s.IsActive);

            if (activeSession == null)
            {
                activeSession = new ExamSession
                {
                    StudentId = student.StudentId,
                    ExamId = examId,
                    SessionToken = Guid.NewGuid().ToString("N"),
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    UserAgent = Request.Headers["User-Agent"].ToString(),
                    StartedAt = now,
                    LastActivityAt = now,
                    IsActive = true
                };

                _context.ExamSessions.Add(activeSession);
                _context.SaveChanges();
            }

            HttpContext.Session.SetString("ExamSessionToken", activeSession.SessionToken);
            activeSession.LastActivityAt = now;
            _context.SaveChanges();

            // ⏱ Timer
            DateTime examEndTime = activeSession.StartedAt.AddMinutes(exam.DurationMinutes);
            int remainingSeconds = Math.Max(0, (int)(examEndTime - now).TotalSeconds);

            // 📚 Load all questions
            var allQuestions = _context.Questions
                .Include(q => q.Choices)
                .Where(q => q.ExamId == examId)
                .OrderBy(q => q.QuestionId)
                .ToList();

            const int QUESTIONS_PER_PAGE = 2;
            int totalQuestions = allQuestions.Count;
            int totalPages = (int)Math.Ceiling(totalQuestions / (double)QUESTIONS_PER_PAGE);
            page = Math.Clamp(page, 1, totalPages);

            int skipCount = (page - 1) * QUESTIONS_PER_PAGE;

            var pageQuestions = allQuestions
                .Skip(skipCount)
                .Take(QUESTIONS_PER_PAGE)
                .ToList();

            var attempts = _context.ExamAttempts
                .Where(a => a.StudentId == student.StudentId && a.ExamId == examId)
                .ToList();

            var attemptLookup = attempts.ToDictionary(a => a.QuestionId);

            var questionViewModels = new List<QuestionViewModel>();
            for (int i = 0; i < pageQuestions.Count; i++)
            {
                var q = pageQuestions[i];
                attemptLookup.TryGetValue(q.QuestionId, out var attempt);

                int globalIndex = skipCount + i;

                questionViewModels.Add(new QuestionViewModel
                {
                    QuestionId = q.QuestionId,
                    QuestionNumber = globalIndex + 1,
                    QuestionText = q.QuestionText,
                    MarkWeight = q.MarkWeight,
                    Choices = q.Choices.ToList(),
                    SelectedChoiceId = attempt?.ChoiceId,
                    IsAnswered = attempt?.ChoiceId != null,
                    IsFlagged = attempt?.IsFlagged ?? false
                });
            }

            var navigation = new List<QuestionNavViewModel>();
            for (int i = 0; i < allQuestions.Count; i++)
            {
                var q = allQuestions[i];
                attemptLookup.TryGetValue(q.QuestionId, out var attempt);

                navigation.Add(new QuestionNavViewModel
                {
                    QuestionId = q.QuestionId,
                    QuestionNumber = i + 1,
                    PageNumber = (i / QUESTIONS_PER_PAGE) + 1,
                    IsAnswered = attempt?.ChoiceId != null,
                    IsFlagged = attempt?.IsFlagged ?? false
                });
            }

            var vm = new TakeExamViewModel
            {
                ExamId = examId,
                ExamTitle = exam.ExamTitle,
                CurrentPage = page,
                QuestionsPerPage = QUESTIONS_PER_PAGE,
                TotalPages = totalPages,
                Questions = questionViewModels,
                Navigation = navigation,
                RemainingSeconds = remainingSeconds
            };

            return View(vm);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAnswer(int ExamId, int CurrentPage, IFormCollection form)
        {
            // =========================
            // 1️⃣ VALIDATE SESSION
            // =========================
            string token = HttpContext.Session.GetString("ExamSessionToken");
            var session = _context.ExamSessions.FirstOrDefault(s =>
                s.SessionToken == token &&
                s.IsActive &&
                s.ExamId == ExamId);

            if (session == null)
            {
                TempData["SessionWarning"] = "⚠️ Session mismatch detected. Admin has been notified.";
            }
            else
            {
                session.LastActivityAt = DateTime.UtcNow;
                _context.SaveChanges();
            }

            // =========================
            // 2️⃣ LOAD STUDENT
            // =========================
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var student = _context.Students.FirstOrDefault(s => s.UserId == userId.Value);
            if (student == null)
                return Unauthorized();

            // =========================
            // 3️⃣ SAVE ANSWERS
            // =========================
            foreach (string key in form.Keys)
            {
                if (key.StartsWith("SelectedChoiceId_") && int.TryParse(form[key], out int choiceId))
                {
                    int questionId = int.Parse(key.Replace("SelectedChoiceId_", ""));

                    var choice = _context.Choices.FirstOrDefault(c => c.ChoiceId == choiceId);
                    bool isCorrect = choice?.IsAnswer ?? false;

                    var attempt = _context.ExamAttempts.FirstOrDefault(a =>
                        a.StudentId == student.StudentId &&
                        a.ExamId == ExamId &&
                        a.QuestionId == questionId);

                    if (attempt == null)
                    {
                        attempt = new ExamAttempt
                        {
                            StudentId = student.StudentId,
                            ExamId = ExamId,
                            QuestionId = questionId,
                            ChoiceId = choiceId,
                            IsCorrect = isCorrect,
                            IsFlagged = false,
                        };
                        _context.ExamAttempts.Add(attempt);
                    }
                    else
                    {
                        attempt.ChoiceId = choiceId;
                        attempt.IsCorrect = isCorrect;
                    }
                }
            }
            _context.SaveChanges();

            // =========================
            // 4️⃣ CALCULATE NEXT PAGE - SIMPLE INCREMENT
            // =========================
            // Simple logic: just go to next page (1 → 2 → 3 → ...)
            int nextPage = CurrentPage;

            // But check if next page exists
            int totalQuestions = _context.Questions.Count(q => q.ExamId == ExamId);
            const int QUESTIONS_PER_PAGE = 2; // MUST MATCH TakeExam method
            int totalPages = (int)Math.Ceiling(totalQuestions / (double)QUESTIONS_PER_PAGE);

            // If we're on the last page or beyond, stay on last page
            if (nextPage > totalPages)
            {
                nextPage = totalPages;
            }

            // =========================
            // 5️⃣ REDIRECT
            // =========================
            return RedirectToAction("TakeExam", new
            {
                examId = ExamId,
                page = nextPage
            });
        }



        [HttpGet, HttpPost]
        public IActionResult SubmitExam(int examId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var student = _context.Students
                .FirstOrDefault(s => s.UserId == userId.Value);

            if (student == null)
                return Unauthorized();

            var studentExam = _context.StudentExams
                .FirstOrDefault(se =>
                    se.StudentId == student.StudentId &&
                    se.ExamId == examId);

            if (studentExam == null)
                return RedirectToAction("MyExams");

            // 🔒 Prevent double submission
            if (studentExam.EndDateTime == null)
            {
                studentExam.EndDateTime = DateTime.Now;
                _context.SaveChanges();
            }
            //close session
            string token = HttpContext.Session.GetString("ExamSessionToken");

            var session = _context.ExamSessions.FirstOrDefault(s =>
                s.SessionToken == token &&
                s.IsActive);

            if (session != null)
            {
                session.IsActive = false;
                _context.SaveChanges();
            }

            HttpContext.Session.Remove("ExamSessionToken");


            return RedirectToAction("Home", new { examId });
        }




        public IActionResult ExamResults()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var student = _context.Students
                .FirstOrDefault(s => s.UserId == userId.Value);

            if (student == null)
                return Unauthorized();

            var results = _context.ExamResults
                .Where(r => r.StudentId == student.StudentId)
                .Include(r => r.Exam)
                .OrderByDescending(r => r.SubmittedAt)
                .ToList();

            return View(results);
        }

        public IActionResult ExamResult(int examId)
        {
            //  Check login
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            //  Get student
            var student = _context.Students
                .FirstOrDefault(s => s.UserId == userId.Value);

            if (student == null)
                return Unauthorized();

            //  Load exam
            var exam = _context.Exams
                .FirstOrDefault(e => e.ExamId == examId);

            if (exam == null)
                return NotFound();

            //  Check if result already exists
            var result = _context.ExamResults
                .FirstOrDefault(r =>
                    r.StudentId == student.StudentId &&
                    r.ExamId == examId);

            if (result != null)
            {
                // ✅ Already generated → just view
                return View(result);
            }

            //  Load attempts
            var attempts = _context.ExamAttempts
                .Where(a =>
                    a.StudentId == student.StudentId &&
                    a.ExamId == examId &&
                    a.ChoiceId != null)
                .ToList();

            int totalQuestions = _context.Questions
                .Count(q => q.ExamId == examId);

            int correctAnswers = attempts.Count(a => a.IsCorrect);

            decimal totalMarks = _context.Questions
                .Where(q => q.ExamId == examId)
                .Sum(q => q.MarkWeight);

            decimal score = attempts.Sum(a =>
                a.IsCorrect
                    ? _context.Questions
                        .Where(q => q.QuestionId == a.QuestionId)
                        .Select(q => q.MarkWeight)
                        .FirstOrDefault()
                    : 0);

            decimal percentage = totalMarks == 0
                ? 0
                : Math.Round((score / totalMarks) * 100, 2);

            string grade =
                percentage >= 85 ? "A" :
                percentage >= 70 ? "B" :
                percentage >= 55 ? "C" :
                percentage >= 40 ? "D" : "F";

            // 6️⃣ Save result
            result = new ExamResult
            {
                StudentId = student.StudentId,
                ExamId = examId,
                TotalQuestions = totalQuestions,
                CorrectAnswers = correctAnswers,
                Score = score,
                Percentage = percentage,
                Grade = grade,
                SubmittedAt = DateTime.Now
            };

            _context.ExamResults.Add(result);
            _context.SaveChanges();

            return View(result);
        }



        public IActionResult MyExams()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var student = _context.Students
                .FirstOrDefault(s => s.UserId == userId.Value);

            if (student == null)
                return Unauthorized();

            var exams = _context.StudentExams
                .Where(se => se.StudentId == student.StudentId)
                .Select(se => se.Exam!)
                .ToList();

            return View(exams);
        }




        public IActionResult DownloadResultPdf(int examId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var student = _context.Students
                .FirstOrDefault(s => s.UserId == userId.Value);

            if (student == null)
                return Unauthorized();

            var exam = _context.Exams.Find(examId);
            if (exam == null)
                return NotFound();

            var result = _context.ExamResults
                .FirstOrDefault(r => r.StudentId == student.StudentId &&
                                     r.ExamId == examId);

            if (result == null)
                return RedirectToAction("ExamResult", new { examId });

            var attempts = _context.ExamAttempts
                .Where(a => a.StudentId == student.StudentId &&
                            a.ExamId == examId)
                .ToList();

            var vm = new StudentExamResultViewModel
            {
                StudentName = student.FullName,
                ExamTitle = exam.ExamTitle,

                TotalQuestions = result.TotalQuestions,
                CorrectAnswers = result.CorrectAnswers,
                Score = result.Score,
                Percentage = result.Percentage,
                Grade = result.Grade,

                IsPassed = result.Percentage >= 50
            };

            foreach (var attempt in attempts)
            {
                var question = _context.Questions
                    .First(q => q.QuestionId == attempt.QuestionId);

                var correctChoice = _context.Choices
                    .First(c => c.QuestionId == question.QuestionId &&
                                c.IsAnswer);

                var selectedChoice = attempt.ChoiceId != null
                    ? _context.Choices.Find(attempt.ChoiceId)?.ChoiceText
                    : null;

                vm.Questions.Add(new StudentQuestionResultViewModel
                {
                    QuestionText = question.QuestionText,
                    SelectedChoice = selectedChoice,
                    CorrectChoice = correctChoice.ChoiceText,
                    IsCorrect = attempt.IsCorrect
                });
            }

            var report = new StudentResultReport(vm);
            var pdf = report.GeneratePdf();

            return File(
                pdf,
                "application/pdf",
                $"Result_{exam.ExamTitle}.pdf"
            );
        }

        private List<List<Question>> BuildQuestionPages(List<Question> questions)
        {
            var pages = new List<List<Question>>();
            var currentPage = new List<Question>();

            foreach (var q in questions)
            {
                int lengthScore = (q.QuestionText?.Length ?? 0);

                int weight = lengthScore > 600 ? 3
                           : lengthScore > 300 ? 2
                           : 1;

                int currentWeight = currentPage.Sum(x =>
                {
                    int len = x.QuestionText?.Length ?? 0;
                    return len > 600 ? 3 : len > 300 ? 2 : 1;
                });

                if (currentWeight + weight > 3)
                {
                    pages.Add(currentPage);
                    currentPage = new List<Question>();
                }

                currentPage.Add(q);
            }

            if (currentPage.Any())
                pages.Add(currentPage);

            return pages;
        }

        //////////////
        ///

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveSingleAnswer(int ExamId, int CurrentPage, int QuestionId, int ChoiceId)
        {
            // Validate session
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Unauthorized();

            var student = _context.Students.FirstOrDefault(s => s.UserId == userId.Value);
            if (student == null)
                return Unauthorized();

            // Save the answer
            var choice = _context.Choices.FirstOrDefault(c => c.ChoiceId == ChoiceId);
            bool isCorrect = choice?.IsAnswer ?? false;

            var attempt = _context.ExamAttempts.FirstOrDefault(a =>
                a.StudentId == student.StudentId &&
                a.ExamId == ExamId &&
                a.QuestionId == QuestionId);

            if (attempt == null)
            {
                attempt = new ExamAttempt
                {
                    StudentId = student.StudentId,
                    ExamId = ExamId,
                    QuestionId = QuestionId,
                    ChoiceId = ChoiceId,
                    IsCorrect = isCorrect,
                    IsFlagged = false,

                };
                _context.ExamAttempts.Add(attempt);
            }
            else
            {
                attempt.ChoiceId = ChoiceId;
                attempt.IsCorrect = isCorrect;

            }

            _context.SaveChanges();
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleFlag(int examId, int questionId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Unauthorized();

            var student = _context.Students.FirstOrDefault(s => s.UserId == userId.Value);
            if (student == null)
                return Unauthorized();

            var attempt = _context.ExamAttempts.FirstOrDefault(a =>
                a.StudentId == student.StudentId &&
                a.ExamId == examId &&
                a.QuestionId == questionId);

            if (attempt == null)
            {
                attempt = new ExamAttempt
                {
                    StudentId = student.StudentId,
                    ExamId = examId,
                    QuestionId = questionId,
                    IsFlagged = true
                };
                _context.ExamAttempts.Add(attempt);
            }
            else
            {
                attempt.IsFlagged = !attempt.IsFlagged;
            }

            _context.SaveChanges();

            return Json(new { isFlagged = attempt.IsFlagged });
        }

    }
}
