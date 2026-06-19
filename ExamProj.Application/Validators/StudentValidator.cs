using ExamProj.Application.DTOs;
using FluentValidation;

namespace ExamProj.Application.Validators
{
    public class StudentValidator : AbstractValidator<StudentCreateDto>
    {
        public StudentValidator()
        {
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage("Ad mütləqdir.")
                .MaximumLength(30).WithMessage("Ad 30 simvoldan çox ola bilməz.");

            RuleFor(s => s.Surname)
                .NotEmpty().WithMessage("Soyad mütləqdir.")
                .MaximumLength(30).WithMessage("Soyad 30 simvoldan çox ola bilməz.");

            RuleFor(s => s.Grade)
                .InclusiveBetween(1, 12).WithMessage("Sinif 1-12 arasında olmalıdır.");
        }
    }
}
