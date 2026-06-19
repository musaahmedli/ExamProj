using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamProj.Domain.Entities
{
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "Adı")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Soyadı")]
        public string Surname { get; set; } = string.Empty;

        [Display(Name = "Sinif")]
        [Column(TypeName = "numeric(2,0)")]
        public int Grade { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
