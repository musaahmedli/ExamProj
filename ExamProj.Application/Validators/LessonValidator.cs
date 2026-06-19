using ExamProj.Application.DTOs;
using FluentValidation;

namespace ExamProj.Application.Validators
{
    public class LessonValidator : AbstractValidator<LessonCreateDto>
    {
        public LessonValidator()
        {
            RuleFor(l => l.Code)
                .NotEmpty().WithMessage("Dərsin kodu mütləqdir.")
                .Length(3, 3).WithMessage("Dərsin kodu tam 3 simvol olmalıdır.");

            RuleFor(l => l.Name)
                .NotEmpty().WithMessage("Dərsin adı mütləqdir.")
                .MaximumLength(30).WithMessage("Dərsin adı 30 simvoldan çox ola bilməz.");

            RuleFor(l => l.Grade)
                .InclusiveBetween(1, 12).WithMessage("Sinif 1-12 arasında olmalıdır.");

            RuleFor(l => l.TeacherName)
                .NotEmpty().WithMessage("Müəllimin adı mütləqdir.")
                .MaximumLength(20).WithMessage("Müəllimin adı 20 simvoldan çox ola bilməz.");

            RuleFor(l => l.TeacherSurname)
                .NotEmpty().WithMessage("Müəllimin soyadı mütləqdir.")
                .MaximumLength(20).WithMessage("Müəllimin soyadı 20 simvoldan çox ola bilməz.");
        }
    }
}
