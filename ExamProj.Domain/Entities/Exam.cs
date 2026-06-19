using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamProj.Domain.Entities
{
    [Table("Exam")]
    public class Exam
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime ExamDate { get; set; }

        [Column(TypeName = "numeric(1,0)")]
        public int Grade { get; set; }

        public int LessonId { get; set; }
        public Lesson? Lesson { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }
    }
}
