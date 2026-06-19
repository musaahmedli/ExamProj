using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamProj.Domain.Entities
{
    public class Lesson
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "Dərsin Kodu")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Dərsin Adı")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Sinif")]
        [Column(TypeName = "numeric(2,0)")]
        public int Grade { get; set; }

        [Display(Name = "Müəllimin Adı")]
        public string TeacherName { get; set; } = string.Empty;

        [Display(Name = "Müəllimin Soyadı")]
        public string TeacherSurname { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
