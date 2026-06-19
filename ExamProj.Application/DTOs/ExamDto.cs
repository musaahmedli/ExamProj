using System.ComponentModel.DataAnnotations;

namespace ExamProj.Application.DTOs
{
    public class ExamCreateDto
    {
        [Required(ErrorMessage = "Dərs mütləq seçilməlidir.")]
        [Display(Name = "Dərs")]
        public int LessonId { get; set; }

        [Required(ErrorMessage = "Şagird mütləq seçilməlidir.")]
        [Display(Name = "Şagird")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "İmtahan tarixi mütləqdir.")]
        [DataType(DataType.Date)]
        [Display(Name = "İmtahan Tarixi")]
        public DateTime ExamDate { get; set; }

        [Required(ErrorMessage = "Qiymət mütləqdir.")]
        [Range(1, 5, ErrorMessage = "Qiymət 1-5 arasında olmalıdır.")]
        [Display(Name = "Qiymət")]
        public int Grade { get; set; }
    }

    public class ExamEditDto : ExamCreateDto
    {
        public int Id { get; set; }
    }

    public class ExamDropdownItemDto
    {
        public int Id { get; set; }
        public string DisplayText { get; set; } = string.Empty;
    }

    public class ExamDropdownsDto
    {
        public IEnumerable<ExamDropdownItemDto> Lessons { get; set; } = [];
        public IEnumerable<ExamDropdownItemDto> Students { get; set; } = [];
    }

    public class ExamResponseDto
    {
        public int Id { get; set; }
        public DateTime ExamDate { get; set; }
        public int Grade { get; set; }
        public int LessonId { get; set; }
        public string LessonName { get; set; } = string.Empty;
        public int StudentId { get; set; }
        public string StudentFullName { get; set; } = string.Empty;
    }
}
