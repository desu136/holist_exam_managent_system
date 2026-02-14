using HEMS.Data;
using HEMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HEMS.Controllers
{
    public class AdminQuestionController : Controller
    {
        private readonly HEMSDbContext _context;

        public AdminQuestionController(HEMSDbContext context)
        {
            _context = context;
        }

        // Show questions for an exam
        public IActionResult Index(int examId)
        {
            if (examId == 0)
            {
                return BadRequest("ExamId missing in Index");
            }

            ViewBag.ExamId = examId;

            var questions = _context.Questions
                .Where(q => q.ExamId == examId)
                .ToList();

            return View(questions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Question question)
        {
            if (!ModelState.IsValid)
            {
                return View(question);
            }

            _context.Questions.Add(question);
            _context.SaveChanges();

            return RedirectToAction("Index", new { examId = question.ExamId });
        }

        [HttpGet]
        public IActionResult Create(int examId)
        {
            if (examId == 0)
            {
                return BadRequest("ExamId is missing.");
            }

            var question = new Question
            {
                ExamId = examId
            };

            return View(question);
        }

        //crud
        // GET: Edit Question
        public IActionResult Edit(int id)
        {
            var question = _context.Questions.Find(id);
            if (question == null)
                return NotFound();

            return View(question);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Question question)
        {
            if (!ModelState.IsValid)
                return View(question);

            _context.Questions.Update(question);
            _context.SaveChanges();

            return RedirectToAction("Index", new { examId = question.ExamId });
        }


        // GET: Confirm Delete Question
        public IActionResult Delete(int id)
        {
            var question = _context.Questions.Find(id);
            if (question == null)
                return NotFound();

            return View(question);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var question = _context.Questions
                .Include(q => q.Choices)
                .FirstOrDefault(q => q.QuestionId == id);

            if (question == null)
                return NotFound();

            // Delete related choices first (to avoid FK constraint issues)
            if (question.Choices != null && question.Choices.Any())
            {
                _context.Choices.RemoveRange(question.Choices);
            }

            var examId = question.ExamId;

            _context.Questions.Remove(question);
            _context.SaveChanges();

            return RedirectToAction("Index", new { examId = examId });
        }

    }
}
