using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using HEMS.ViewModels;

namespace HEMS.Reports
{
    public class StudentResultReport : IDocument
    {
        private readonly StudentExamResultViewModel _vm;

        public StudentResultReport(StudentExamResultViewModel vm)
        {
            _vm = vm;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().AlignCenter().Text(text =>
                {
                    text.DefaultTextStyle(x =>
                        x.FontSize(9).FontColor(Colors.Grey.Darken2));

                    text.Span("HEMS – Student Result Report");
                });
            });
        }

        void ComposeHeader(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().Text("Student Exam Result")
                    .FontSize(20)
                    .Bold();

                col.Item().Text($"Student: {_vm.StudentName}");
                col.Item().Text($"Exam: {_vm.ExamTitle}");
                col.Item().Text($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm}");

                col.Item().PaddingVertical(10)
                    .LineHorizontal(1);
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(10);

                col.Item().Text("📊 Result Summary")
                    .FontSize(14)
                    .Bold();

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn();
                        c.RelativeColumn();
                    });

                    Row(table, "Total Questions", _vm.TotalQuestions);
                    Row(table, "Correct Answers", _vm.CorrectAnswers);
                    Row(table, "Score", _vm.Score);
                    Row(table, "Percentage", $"{_vm.Percentage}%");
                    Row(table, "Grade", _vm.Grade);
                    Row(table, "Status", _vm.IsPassed ? "PASS" : "FAIL");
                });

                col.Item().PaddingTop(15);

                col.Item().Text("🧩 Question Breakdown")
                    .FontSize(14)
                    .Bold();

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.ConstantColumn(30);
                        c.RelativeColumn(3);
                        c.RelativeColumn(2);
                        c.RelativeColumn(2);
                        c.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        HeaderCell(header.Cell(), "#");
                        HeaderCell(header.Cell(), "Question");
                        HeaderCell(header.Cell(), "Your Answer");
                        HeaderCell(header.Cell(), "Correct Answer");
                        HeaderCell(header.Cell(), "Result");
                    });

                    int index = 1;
                    foreach (var q in _vm.Questions)
                    {
                        table.Cell().AlignCenter().Text(index++.ToString());
                        table.Cell().Text(q.QuestionText);
                        table.Cell().Text(q.SelectedChoice ?? "-");
                        table.Cell().Text(q.CorrectChoice);
                        table.Cell().AlignCenter().Text(q.IsCorrect ? "✔" : "✘");
                    }
                });
            });
        }

        void Row(TableDescriptor table, string label, object value)
        {
            table.Cell().Text(label).SemiBold();
            table.Cell().Text(value?.ToString() ?? "-");
        }

        // ✅ Version-safe header cell helper
        void HeaderCell(IContainer container, string text)
        {
            container
                .Background(Colors.Grey.Lighten3)
                .Padding(5)
                .AlignCenter()
                .AlignMiddle()
                .Text(text)
                .SemiBold();
        }
    }
}
