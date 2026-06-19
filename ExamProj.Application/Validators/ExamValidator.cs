using ExamProj.Application.DTOs;
using FluentValidation;

namespace ExamProj.Application.Validators
{
    public class ExamValidator : AbstractValidator<ExamCreateDto>
    {
        public ExamValidator()
        {
            RuleFor(e => e.LessonId)
                .GreaterThan(0).WithMessage("Dərs mütləq seçilməlidir.");

            RuleFor(e => e.StudentId)
                .GreaterThan(0).WithMessage("Şagird mütləq seçilməlidir.");

            RuleFor(e => e.ExamDate)
                .NotEmpty().WithMessage("İmtahan tarixi mütləqdir.")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("İmtahan tarixi gələcək ola bilməz.");

            RuleFor(e => e.Grade)
                .InclusiveBetween(1, 5).WithMessage("Qiymət 1-5 arasında olmalıdır.");
        }
    }
}
