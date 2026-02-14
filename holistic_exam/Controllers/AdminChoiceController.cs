using HEMS.Data;
using HEMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace HEMS.Controllers
{
    public class AdminChoiceController : Controller
    {
        private readonly HEMSDbContext _context;

        public AdminChoiceController(HEMSDbContext context)
        {
            _context = context;
        }

        // Show choices for a question
        public IActionResult Index(int questionId)
        {
            if (questionId == 0)
            {
                return BadRequest("QuestionId missing in Index");
            }

            var question = _context.Questions.FirstOrDefault(q => q.QuestionId == questionId);
            if (question == null)
            {
                return NotFound("Question not found");
            }

            var choices = _context.Choices
                .Where(c => c.QuestionId == questionId)
                .ToList();

            // Pass both IDs to the view
            ViewBag.QuestionId = questionId;
            ViewBag.ExamId = question.ExamId;

            return View(choices);
        }

        // GET: Create Choice
        public IActionResult Create(int questionId)
        {
            if (questionId == 0)
                return BadRequest("QuestionId missing");

            var choice = new Choice
            {
                QuestionId = questionId
            };

            return View(choice);
        }

        // POST: Create Choice
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Choice choice)
        {
            if (!ModelState.IsValid)
            {
                return View(choice);
            }

            // Only one correct answer per question
            if (choice.IsAnswer)
            {
                var existingCorrect = _context.Choices
                    .Where(c => c.QuestionId == choice.QuestionId && c.IsAnswer)
                    .ToList();

                foreach (var c in existingCorrect)
                {
                    c.IsAnswer = false;
                }
            }

            _context.Choices.Add(choice);
            _context.SaveChanges();

            return RedirectToAction("Index", new { questionId = choice.QuestionId });
        }
        //crud
        // GET: Edit Choice
        public IActionResult Edit(int id)
        {
            var choice = _context.Choices.Find(id);
            if (choice == null)
                return NotFound();

            return View(choice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Choice choice)
        {
            if (!ModelState.IsValid)
                return View(choice);

            // If marking this as correct, unmark others
            if (choice.IsAnswer)
            {
                var existingCorrect = _context.Choices
                  .Where(c => c.QuestionId == choice.QuestionId && c.IsAnswer)
                    .ToList();

                foreach (var c in existingCorrect)
                {
                    c.IsAnswer = false;
                }

            }

            _context.Choices.Update(choice);
            _context.SaveChanges();

            return RedirectToAction("Index", new { questionId = choice.QuestionId });
        }

        // GET: Confirm Delete Choice
        public IActionResult Delete(int id)
        {
            var choice = _context.Choices.Find(id);
            if (choice == null)
                return NotFound();

            return View(choice);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var choice = _context.Choices.Find(id);
            if (choice == null)
                return NotFound();

            var questionId = choice.QuestionId;

            _context.Choices.Remove(choice);
            _context.SaveChanges();

            return RedirectToAction("Index", new { questionId = questionId });
        }

    }
}
