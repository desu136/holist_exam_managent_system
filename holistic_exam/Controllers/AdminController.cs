using HEMS.Data;
using HEMS.Filters;
using HEMS.Models;
using HEMS.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.IO;
using System.Linq;

namespace HEMS.Controllers
{
    [AuthorizeSession]
    public class AdminController : Controller
    {
        private readonly HEMSDbContext _context;

        public AdminController(HEMSDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            return View();
        }
        [HttpGet]
        public IActionResult BulkUploadQuestions()
        {
            ViewBag.Exams = new SelectList(_context.Exams, "ExamId", "ExamTitle");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BulkUploadQuestions(BulkQuestionUploadViewModel model)
        {
            if (model.File == null || model.File.Length == 0)
                return BadRequest("File is required");

            using var reader = new StreamReader(model.File.OpenReadStream());
            reader.ReadLine(); // skip header

            var questionMap = new Dictionary<string, Question>();

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');

                string questionText = values[1];
                int mark = int.Parse(values[2]);
                string choiceText = values[3];
                bool isCorrect = bool.Parse(values[4]);

                if (!questionMap.ContainsKey(questionText))
                {
                    var question = new Question
                    {
                        ExamId = model.ExamId,
                        QuestionText = questionText,
                        MarkWeight = mark
                    };

                    _context.Questions.Add(question);
                    _context.SaveChanges();

                    questionMap[questionText] = question;
                }

                _context.Choices.Add(new Choice
                {
                    QuestionId = questionMap[questionText].QuestionId,
                    ChoiceText = choiceText,
                    IsAnswer = isCorrect
                });
            }

            _context.SaveChanges();
            return RedirectToAction("ExamDetails", new { id = model.ExamId });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BulkUploadStudents(BulkStudentUploadViewModel model)
        {
            using var reader = new StreamReader(model.File.OpenReadStream());
            reader.ReadLine(); // header

            var studentRole = _context.Roles.First(r => r.RoleName == "Student");

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');

                string fullName = values[0];
                string gender = values[1];

                int nextId = _context.Users.Count() + 1;

                string username = fullName.ToLower().Replace(" ", ".") + nextId;
                string password = fullName.Split(' ')[0].ToLower() + nextId;

                var user = new User
                {
                    Username = username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                    RoleId = studentRole.RoleId
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                _context.Students.Add(new Student
                {
                    FullName = fullName,
                    Gender = gender,
                    UserId = user.UserId
                });
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
