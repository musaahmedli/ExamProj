using System.ComponentModel.DataAnnotations;

namespace ExamProj.Application.DTOs
{
    public class LessonCreateDto
    {
        [Required(ErrorMessage = "Dərs kodu mütləqdir.")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Dərs kodu tam 3 simvol olmalıdır.")]
        [Display(Name = "Dərsin Kodu")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Dərsin adı mütləqdir.")]
        [Display(Name = "Dərsin Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sinif mütləqdir.")]
        [Range(1, 12, ErrorMessage = "Sinif 1-12 arasında olmalıdır.")]
        [Display(Name = "Sinif")]
        public int Grade { get; set; }

        [Required(ErrorMessage = "Müəllimin adı mütləqdir.")]
        [Display(Name = "Müəllimin Adı")]
        public string TeacherName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Müəllimin soyadı mütləqdir.")]
        [Display(Name = "Müəllimin Soyadı")]
        public string TeacherSurname { get; set; } = string.Empty;
    }

    public class LessonEditDto : LessonCreateDto
    {
        public int Id { get; set; }
    }

    public class LessonResponseDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Grade { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public string TeacherSurname { get; set; } = string.Empty;
    }
}
