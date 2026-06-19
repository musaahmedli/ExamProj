using System.ComponentModel.DataAnnotations;

namespace ExamProj.Application.DTOs
{
    public class StudentCreateDto
    {
        [Required(ErrorMessage = "Ad mütləqdir.")]
        [Display(Name = "Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad mütləqdir.")]
        [Display(Name = "Soyadı")]
        public string Surname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sinif mütləqdir.")]
        [Range(1, 12, ErrorMessage = "Sinif 1-12 arasında olmalıdır.")]
        [Display(Name = "Sinif")]
        public int Grade { get; set; }
    }

    public class StudentEditDto : StudentCreateDto
    {
        public int Id { get; set; }
    }

    public class StudentResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public int Grade { get; set; }
        public string FullName => $"{Name} {Surname}";
    }
}
